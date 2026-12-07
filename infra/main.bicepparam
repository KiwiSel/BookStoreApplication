using 'main.bicep'

param suffix = '3tsh8'
param imageTag = readEnvironmentVariable('IMAGE_TAG', 'latest')

// secrets are read from environment variables at deploy time, never committed
param postgresAdminPassword = readEnvironmentVariable('POSTGRES_ADMIN_PASSWORD')
param jwtKey = readEnvironmentVariable('JWT_KEY')
param clientIp = readEnvironmentVariable('CLIENT_IP', '')
