import re
import xml.etree.ElementTree as ET
from pathlib import Path


def read_strings(path):
    strings = {}
    for entry in ET.parse(path).findall('data'):
        key = entry.attrib['name']
        if key in strings:
            raise SystemExit(f'{path}: duplicate key {key}')
        strings[key] = entry.findtext('value', '')
    return strings


resources = Path('Bloxstrap/Resources')
source = read_strings(resources / 'Strings.resx')
vietnamese = read_strings(resources / 'Strings.vi.resx')
placeholders = re.compile(r'\{[^{}]+\}')
errors = []
for key, original in source.items():
    translation = vietnamese.get(key, '')
    if not translation.strip():
        errors.append(f'{key}: missing Vietnamese text')
    elif sorted(placeholders.findall(original)) != sorted(placeholders.findall(translation)):
        errors.append(f'{key}: mismatched placeholders')

if errors:
    raise SystemExit('\n'.join(errors))
print(f'Checked {len(source)} Vietnamese strings.')
