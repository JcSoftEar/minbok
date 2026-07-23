import pymysql
conn = pymysql.connect(host='192.168.31.107', port=3306, user='minbok', password='ZTyWXbcRMwXQQf8A', database='minbok', charset='utf8mb4')
cur = conn.cursor()
cur.execute('SELECT MAX(Id) FROM biz_package_permission')
max_id = cur.fetchone()[0]
print(f'Max ID: {max_id}')
cur.execute('SELECT Id, PackageId, PermissionCode FROM biz_package_permission ORDER BY Id')
for row in cur.fetchall():
    print(f'  {row}')
conn.close()
