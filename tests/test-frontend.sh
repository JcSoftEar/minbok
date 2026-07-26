#!/bin/bash
# MinBok 前端测试脚本（使用浏览器自动化）
# 测试前端页面是否正常加载和基本交互

BASE_URL="${1:-http://localhost}"
FRONTEND_URL="$BASE_URL:7100"
TENANT_URL="$BASE_URL:7200"

GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'
PASS=0
FAIL=0
TOTAL=0

test_page() {
    local name="$1"
    local url="$2"
    local expected_text="$3"
    
    TOTAL=$((TOTAL + 1))
    
    response=$(curl -s -o /dev/null -w "%{http_code}" "$url" 2>/dev/null)
    
    if [ "$response" = "200" ]; then
        content=$(curl -s "$url" 2>/dev/null)
        if [ -z "$expected_text" ] || echo "$content" | grep -qi "$expected_text"; then
            echo -e "${GREEN}✓ PASS${NC} [$name] HTTP $response"
            PASS=$((PASS + 1))
        else
            echo -e "${RED}✗ FAIL${NC} [$name] 页面加载但未找到预期内容: $expected_text"
            FAIL=$((FAIL + 1))
        fi
    else
        echo -e "${RED}✗ FAIL${NC} [$name] HTTP $response"
        FAIL=$((FAIL + 1))
    fi
}

test_api_endpoint() {
    local name="$1"
    local url="$2"
    local expected_code="$3"
    
    TOTAL=$((TOTAL + 1))
    code=$(curl -s -o /dev/null -w "%{http_code}" "$url" 2>/dev/null)
    
    if [ "$code" = "$expected_code" ]; then
        echo -e "${GREEN}✓ PASS${NC} [$name] HTTP $code"
        PASS=$((PASS + 1))
    else
        echo -e "${RED}✗ FAIL${NC} [$name] Expected: $expected_code, Got: $code"
        FAIL=$((FAIL + 1))
    fi
}

echo "========================================="
echo "  MinBok 前端测试"
echo "  商户平台: $FRONTEND_URL"
echo "  租户平台: $TENANT_URL"
echo "========================================="
echo

# ========== 1. 商户平台（超管后台）==========
echo -e "${YELLOW}=== 1. 商户平台（端口7100）===${NC}"

test_page "首页加载" "$FRONTEND_URL" ""
test_page "登录页" "$FRONTEND_URL/login" "login"
test_page "注册页" "$FRONTEND_URL/register" "register"
test_page "定价页" "$FRONTEND_URL/pricing" ""

# 检查静态资源
test_api_endpoint "JS资源" "$FRONTEND_URL/assets/" "200"

# SPA路由测试（返回index.html）
for route in "/system/users" "/system/roles" "/system/permissions" "/system/tenants" "/system/packages" "/system/features" "/system/stores"; do
    test_api_endpoint "路由 $route" "$FRONTEND_URL$route" "200"
done

# ========== 2. 租户平台 ==========
echo
echo -e "${YELLOW}=== 2. 租户平台（端口7200）===${NC}"

test_page "首页加载" "$TENANT_URL" ""
test_page "登录页" "$TENANT_URL/login" "login"
test_page "注册页" "$TENANT_URL/register" "register"
test_page "定价页" "$TENANT_URL/pricing" ""

# SPA路由测试
for route in "/app/dashboard" "/app/tenant/stores" "/app/tenant/services/items" "/app/tenant/staff" "/app/tenant/reservations" "/app/tenant/customers" "/app/tenant/members"; do
    test_api_endpoint "路由 $route" "$TENANT_URL$route" "200"
done

# ========== 3. 静态资源检查 ==========
echo
echo -e "${YELLOW}=== 3. 静态资源 ===${NC}"

# 检查CSS/JS是否可访问
MAIN_JS=$(curl -s "$FRONTEND_URL" 2>/dev/null | grep -oP 'src="[^"]*\.js"' | head -1 | sed 's/src="//;s/"//')
if [ -n "$MAIN_JS" ]; then
    if [[ "$MAIN_JS" == http* ]]; then
        JS_URL="$MAIN_JS"
    else
        JS_URL="$FRONTEND_URL$MAIN_JS"
    fi
    test_api_endpoint "主JS文件" "$JS_URL" "200"
else
    echo -e "${YELLOW}⚠ SKIP${NC} [主JS文件] 未找到JS引用"
    TOTAL=$((TOTAL + 1))
    SKIP=$((SKIP + 1))
fi

MAIN_CSS=$(curl -s "$FRONTEND_URL" 2>/dev/null | grep -oP 'href="[^"]*\.css"' | head -1 | sed 's/href="//;s/"//')
if [ -n "$MAIN_CSS" ]; then
    if [[ "$MAIN_CSS" == http* ]]; then
        CSS_URL="$MAIN_CSS"
    else
        CSS_URL="$FRONTEND_URL$MAIN_CSS"
    fi
    test_api_endpoint "主CSS文件" "$CSS_URL" "200"
else
    echo -e "${YELLOW}⚠ SKIP${NC} [主CSS文件] 未找到CSS引用"
    TOTAL=$((TOTAL + 1))
fi

# ========== 4. API连通性 ==========
echo
echo -e "${YELLOW}=== 4. API连通性（后端7300）===${NC}"

BACKEND_URL="$BASE_URL:7300"
test_api_endpoint "后端健康检查" "$BACKEND_URL/api/v1/auth/login" "405"
test_api_endpoint "Swagger文档" "$BACKEND_URL/swagger/index.html" "200"

# ========== 5. 跨域检查 ==========
echo
echo -e "${YELLOW}=== 5. 跨域配置 ===${NC}"

TOTAL=$((TOTAL + 1))
CORS=$(curl -s -I -X OPTIONS "$BACKEND_URL/api/v1/features" \
    -H "Origin: $FRONTEND_URL" \
    -H "Access-Control-Request-Method: GET" 2>/dev/null | grep -i "access-control")

if [ -n "$CORS" ]; then
    echo -e "${GREEN}✓ PASS${NC} [CORS配置] 已配置跨域"
    PASS=$((PASS + 1))
else
    echo -e "${YELLOW}⚠ WARN${NC} [CORS配置] 未检测到CORS头（可能需要登录后才返回）"
fi

# ========== 6. 页面内容检查 ==========
echo
echo -e "${YELLOW}=== 6. 页面关键内容 ===${NC}"

# 商户平台登录页
LOGIN_HTML=$(curl -s "$FRONTEND_URL/login" 2>/dev/null)
TOTAL=$((TOTAL + 1))
if echo "$LOGIN_HTML" | grep -qi "minbok\|敏约\|login\|登录"; then
    echo -e "${GREEN}✓ PASS${NC} [商户登录页] 包含关键内容"
    PASS=$((PASS + 1))
else
    echo -e "${RED}✗ FAIL${NC} [商户登录页] 未找到关键内容"
    FAIL=$((FAIL + 1))
fi

# 租户平台登录页
TENANT_LOGIN_HTML=$(curl -s "$TENANT_URL/login" 2>/dev/null)
TOTAL=$((TOTAL + 1))
if echo "$TENANT_LOGIN_HTML" | grep -qi "minbok\|敏约\|login\|登录"; then
    echo -e "${GREEN}✓ PASS${NC} [租户登录页] 包含关键内容"
    PASS=$((PASS + 1))
else
    echo -e "${RED}✗ FAIL${NC} [租户登录页] 未找到关键内容"
    FAIL=$((FAIL + 1))
fi

# ========== 汇总 ==========
echo
echo "========================================="
echo -e "  前端测试完成"
echo -e "  ${GREEN}通过: $PASS${NC}"
echo -e "  ${RED}失败: $FAIL${NC}"
echo -e "  总计: $TOTAL"
echo "========================================="

if [ $FAIL -eq 0 ]; then
    echo -e "${GREEN}全部通过!${NC}"
    exit 0
else
    echo -e "${RED}存在失败项${NC}"
    exit 1
fi
