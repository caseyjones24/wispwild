import sys
from PIL import Image
f=sys.argv[2:];im=[Image.open(x+'.png').convert('RGB') for x in f];o=Image.new('RGB',(sum(i.width for i in im),max(i.height for i in im)));x=0
for i in im:o.paste(i,(x,0));x+=i.width
o.save(sys.argv[1])
