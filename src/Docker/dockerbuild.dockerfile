# Create EXE release
FROM amake/innosetup:latest AS exe-release
USER xclient
WORKDIR /work/Staging

# Copy the build files from C# build to build image
COPY Staging .

# Copy the Setup files
WORKDIR /work
COPY Setup/ ./

# Fill in SQLPro version
RUN versionNumber=$(cat /work/Staging/ClientApp/assets/version.txt) && sed -i "s|##versionNumber##|${versionNumber}|" Installer.iss 

# No idea why I have to do this if I'm building in Windows
# RUN rm -R Output

# Run inno setup
RUN iscc Installer.iss

# Create image for extracting the files 
FROM alpine:3.15.4
WORKDIR /app

# Copy exe output
COPY --from=exe-release /work/Output .