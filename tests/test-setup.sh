#!/bin/bash
# MinBok 测试数据初始化脚本
# 使用方法: bash test-setup.sh [base_url]

BASE_URL="${1:-http://localhost:7300}"
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo "========================================="
echo "  MinBok 测试数据初始化"
echo "  Base URL: $BASE_URL"
echo "========================================="
echo

# 1. 管理员登录
echo -e "${YELLOW}1. 管理员登录...${NC}"
LOGIN=$(curl -s -X POST "$BASE_URL/api/v1/auth/login" \
    -H "Content-Type: application/json" \
    -d '{"username":"admin","password":"admin123"}' 2>/dev/null)

TOKEN=$(echo "$LOGIN" | python -c "import sys,json; print(json.load(sys.stdin).get('token',''))" 2>/dev/null)

if [ -z "$TOKEN" ]; then
    echo -e "${RED}✗ 管理员登录失败${NC}"
    echo "  Response: $LOGIN"
    exit 1
fi
echo -e "${GREEN}✓ 登录成功${NC}"

# 2. 检查是否已有测试租户
echo
echo -e "${YELLOW}2. 检查现有租户...${NC}"
TENANTS=$(curl -s -X GET "$BASE_URL/api/v1/system/tenants" \
    -H "Authorization: Bearer $TOKEN" 2>/dev/null)

EXISTING=$(echo "$TENANTS" | python -c "
import sys,json
data = json.load(sys.stdin)
items = data.get('items', data) if isinstance(data, dict) else data
count = len(items) if isinstance(items, list) else 0
print(count)
" 2>/dev/null)

echo "  现有租户数: $EXISTING"

if [ "$EXISTING" -gt "0" ] 2>/dev/null; then
    echo -e "${YELLOW}  已有租户数据，跳过创建${NC}"
else
    # 3. 创建测试租户
    echo
    echo -e "${YELLOW}3. 创建测试租户...${NC}"
    
    TENANT_DATA='{
        "tenantName": "测试美容院",
        "tenantCode": "TEST01",
        "contactName": "张经理",
        "contactPhone": "13800138000",
        "packageId": 4,
        "industryType": 1,
        "monthOrderLimit": 500,
        "staffLimit": 20,
        "storeLimit": 3,
        "smsBalance": 100
    }'
    
    CREATE_RESPONSE=$(curl -s -X POST "$BASE_URL/api/v1/system/tenants" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $TOKEN" \
        -d "$TENANT_DATA" 2>/dev/null)
    
    TENANT_ID=$(echo "$CREATE_RESPONSE" | python -c "import sys,json; print(json.load(sys.stdin).get('id',''))" 2>/dev/null)
    
    if [ -n "$TENANT_ID" ]; then
        echo -e "${GREEN}✓ 租户创建成功 ID=$TENANT_ID${NC}"
    else
        echo -e "${RED}✗ 租户创建失败${NC}"
        echo "  Response: $CREATE_RESPONSE"
    fi
fi

# 4. 检查功能开关
echo
echo -e "${YELLOW}4. 检查功能开关...${NC}"
FEATURES=$(curl -s -X GET "$BASE_URL/api/v1/features" \
    -H "Authorization: Bearer $TOKEN" 2>/dev/null)

for feature in "ai_chat_bot" "ai_assistant" "wechat_official_account" "booking" "staff" "customer"; do
    if echo "$FEATURES" | grep -q "$feature"; then
        echo -e "  ${GREEN}✓${NC} $feature"
    else
        echo -e "  ${RED}✗${NC} $feature (缺失)"
    fi
done

# 5. 检查套餐
echo
echo -e "${YELLOW}5. 检查套餐...${NC}"
PACKAGES=$(curl -s -X GET "$BASE_URL/api/v1/packages" \
    -H "Authorization: Bearer $TOKEN" 2>/dev/null)

echo "$PACKAGES" | python -c "
import sys,json
data = json.load(sys.stdin)
items = data.get('items', data) if isinstance(data, dict) else data
if isinstance(items, list):
    for p in items:
        name = p.get('name', 'Unknown')
        level = p.get('level', '?')
        price = p.get('price', 0)
        print(f'  Level {level}: {name} - ¥{price}')
else:
    print('  无法解析套餐数据')
" 2>/dev/null

echo
echo "========================================="
echo -e "${GREEN}初始化完成${NC}"
echo "========================================="
echo
echo "后续步骤:"
echo "  1. 运行测试: bash tests/test-api.sh"
echo "  2. 或手动访问: $BASE_URL"
echo
