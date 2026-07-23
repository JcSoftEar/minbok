import pymysql
conn = pymysql.connect(host='192.168.31.107', port=3306, user='minbok', password='ZTyWXbcRMwXQQf8A', database='minbok', charset='utf8mb4')
cur = conn.cursor()

# Check if columns exist
cur.execute("SHOW COLUMNS FROM biz_tenant LIKE 'ApprovalTime'")
exists = cur.fetchone()
if not exists:
    cur.execute("ALTER TABLE biz_tenant ADD COLUMN ApprovalTime datetime(6) NULL")
    print("Added ApprovalTime column")
else:
    print("ApprovalTime already exists")

cur.execute("SHOW COLUMNS FROM biz_tenant LIKE 'ApproverId'")
exists = cur.fetchone()
if not exists:
    cur.execute("ALTER TABLE biz_tenant ADD COLUMN ApproverId bigint NULL")
    print("Added ApproverId column")
else:
    print("ApproverId already exists")

conn.commit()
conn.close()
print("Done")
