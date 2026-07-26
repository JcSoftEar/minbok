#!/bin/bash
# MinBok 全量测试入口
# 使用方法: bash test-all.sh [base_url]

BASE_URL="${1:-http://localhost}"
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo "========================================="
echo "  MinBok 全量测试"
echo "  Base URL: $BASE_URL"
echo "  Time: $(date '+%Y-%m-%d %H:%M:%S')"
echo "========================================="
echo

# 检查服务是否启动
echo -e "${YELLOW}检查服务状态...${NC}"

BACKEND_OK=false
FRONTEND_OK=false
TENANT_OK=false

if curl -s -o /dev/null -w "%{http_code}" "$BASE_URL:7300/swagger/index.html" 2>/dev/null | grep -q "200"; then
    echo -e "  ${GREEN}✓${NC} 后端 (7300) 运行中"
    BACKEND_OK=true
else
    echo -e "  ${RED}✗${NC} 后端 (7300) 未启动"
fi

if curl -s -o /dev/null -w "%{http_code}" "$BASE_URL:7100" 2>/dev/null | grep -q "200"; then
    echo -e "  ${GREEN}✓${NC} 商户平台 (7100) 运行中"
    FRONTEND_OK=true
else
    echo -e "  ${RED}✗${NC} 商户平台 (7100) 未启动"
fi

if curl -s -o /dev/null -w "%{http_code}" "$BASE_URL:7200" 2>/dev/null | grep -q "200"; then
    echo -e "  ${GREEN}✓${NC} 租户平台 (7200) 运行中"
    TENANT_OK=true
else
    echo -e "  ${RED}✗${NC} 租户平台 (7200) 未启动"
fi

echo

# 运行测试
BACKEND_PASS=0
BACKEND_FAIL=0
FRONTEND_PASS=0
FRONTEND_FAIL=0

if [ "$BACKEND_OK" = true ]; then
    echo -e "${YELLOW}==========================================${NC}"
    echo -e "${YELLOW}  运行后端API测试${NC}"
    echo -e "${YELLOW}==========================================${NC}"
    bash "$(dirname "$0")/test-api.sh" "$BASE_URL"
    BACKEND_RESULT=$?
    
    # 提取结果（简化处理）
    if [ $BACKEND_RESULT -eq 0 ]; then
        echo -e "${GREEN}后端测试全部通过${NC}"
    else
        echo -e "${RED}后端测试存在失败项${NC}"
    fi
else
    echo -e "${YELLOW}跳过后端测试（服务未启动）${NC}"
fi

echo

if [ "$FRONTEND_OK" = true ] || [ "$TENANT_OK" = true ]; then
    echo -e "${YELLOW}==========================================${NC}"
    echo -e "${YELLOW}  运行前端测试${NC}"
    echo -e "${YELLOW}==========================================${NC}"
    bash "$(dirname "$0")/test-frontend.sh" "$BASE_URL"
    FRONTEND_RESULT=$?
    
    if [ $FRONTEND_RESULT -eq 0 ]; then
        echo -e "${GREEN}前端测试全部通过${NC}"
    else
        echo -e "${RED}前端测试存在失败项${NC}"
    fi
else
    echo -e "${YELLOW}跳过前端测试（服务未启动）${NC}"
fi

# ========== 最终汇总 ==========
echo
echo "========================================="
echo -e "  全量测试完成"
echo -e "  Time: $(date '+%Y-%m-%d %H:%M:%S')"
echo "========================================="

if [ "$BACKEND_OK" = true ] && [ "$FRONTEND_OK" = true ]; then
    if [ ${BACKEND_RESULT:-1} -eq 0 ] && [ ${FRONTEND_RESULT:-1} -eq 0 ]; then
        echo -e "${GREEN}全部通过!${NC}"
        exit 0
    else
        echo -e "${RED}存在失败项${NC}"
        exit 1
    fi
else
    echo -e "${YELLOW}部分服务未启动，测试不完整${NC}"
    exit 2
fi
