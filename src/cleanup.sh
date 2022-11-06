clear
echo "This script reverts all changes and removes all ignored filed from the project"
echo "Close this script if you don't want to do this"
echo "Press any key to continue"
while [ true ] ; do
read -t 3 -n 1
if [ $? = 0 ] ; then
git reset --hard HEAD
git clean -d -x -f
exit ;
fi
done
