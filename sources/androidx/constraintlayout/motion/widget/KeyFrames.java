package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.util.Log;
import android.util.Xml;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.widget.ConstraintAttribute;
import androidx.constraintlayout.widget.ConstraintLayout;
import java.io.IOException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Set;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyFrames {
    public static final int UNSET = -1;
    public static final HashMap b;
    public final HashMap a = new HashMap();

    static {
        HashMap map = new HashMap();
        b = map;
        try {
            map.put("KeyAttribute", KeyAttributes.class.getConstructor(null));
            map.put(TypedValues.PositionType.NAME, KeyPosition.class.getConstructor(null));
            map.put(TypedValues.CycleType.NAME, KeyCycle.class.getConstructor(null));
            map.put("KeyTimeCycle", KeyTimeCycle.class.getConstructor(null));
            map.put(TypedValues.TriggerType.NAME, KeyTrigger.class.getConstructor(null));
        } catch (NoSuchMethodException e) {
            Log.e("KeyFrames", "unable to load", e);
        }
    }

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public KeyFrames(Context context, XmlPullParser xmlPullParser) {
        HashMap map;
        HashMap map2;
        Key keyTimeCycle;
        try {
            int eventType = xmlPullParser.getEventType();
            Key key = null;
            while (eventType != 1) {
                if (eventType == 2) {
                    String name = xmlPullParser.getName();
                    if (b.containsKey(name)) {
                        switch (name.hashCode()) {
                            case -300573030:
                                if (!name.equals("KeyTimeCycle")) {
                                    throw new NullPointerException("Key " + name + " not found");
                                }
                                keyTimeCycle = new KeyTimeCycle();
                                keyTimeCycle.load(context, Xml.asAttributeSet(xmlPullParser));
                                addKey(keyTimeCycle);
                                key = keyTimeCycle;
                                break;
                                break;
                            case -298435811:
                                if (!name.equals("KeyAttribute")) {
                                    throw new NullPointerException("Key " + name + " not found");
                                }
                                keyTimeCycle = new KeyAttributes();
                                keyTimeCycle.load(context, Xml.asAttributeSet(xmlPullParser));
                                addKey(keyTimeCycle);
                                key = keyTimeCycle;
                                break;
                                break;
                            case 540053991:
                                if (!name.equals(TypedValues.CycleType.NAME)) {
                                    throw new NullPointerException("Key " + name + " not found");
                                }
                                keyTimeCycle = new KeyCycle();
                                keyTimeCycle.load(context, Xml.asAttributeSet(xmlPullParser));
                                addKey(keyTimeCycle);
                                key = keyTimeCycle;
                                break;
                                break;
                            case 1153397896:
                                if (!name.equals(TypedValues.PositionType.NAME)) {
                                    throw new NullPointerException("Key " + name + " not found");
                                }
                                keyTimeCycle = new KeyPosition();
                                keyTimeCycle.load(context, Xml.asAttributeSet(xmlPullParser));
                                addKey(keyTimeCycle);
                                key = keyTimeCycle;
                                break;
                                break;
                            case 1308496505:
                                if (!name.equals(TypedValues.TriggerType.NAME)) {
                                    throw new NullPointerException("Key " + name + " not found");
                                }
                                keyTimeCycle = new KeyTrigger();
                                keyTimeCycle.load(context, Xml.asAttributeSet(xmlPullParser));
                                addKey(keyTimeCycle);
                                key = keyTimeCycle;
                                break;
                                break;
                            default:
                                throw new NullPointerException("Key " + name + " not found");
                        }
                    }
                    if (name.equalsIgnoreCase(ViewTransition.CUSTOM_ATTRIBUTE)) {
                        if (key != null && (map2 = key.d) != null) {
                            ConstraintAttribute.parse(context, xmlPullParser, map2);
                        }
                    } else if (name.equalsIgnoreCase(ViewTransition.CUSTOM_METHOD) && key != null && (map = key.d) != null) {
                        ConstraintAttribute.parse(context, xmlPullParser, map);
                    }
                } else if (eventType == 3 && ViewTransition.KEY_FRAME_SET_TAG.equals(xmlPullParser.getName())) {
                    return;
                }
                eventType = xmlPullParser.next();
            }
        } catch (IOException e) {
            Log.e("KeyFrames", "Error parsing XML resource", e);
        } catch (XmlPullParserException e2) {
            Log.e("KeyFrames", "Error parsing XML resource", e2);
        }
    }

    public void addAllFrames(MotionController motionController) {
        ArrayList arrayList = (ArrayList) this.a.get(-1);
        if (arrayList != null) {
            motionController.w.addAll(arrayList);
        }
    }

    public void addFrames(MotionController motionController) {
        Integer numValueOf = Integer.valueOf(motionController.c);
        HashMap map = this.a;
        ArrayList arrayList = (ArrayList) map.get(numValueOf);
        if (arrayList != null) {
            motionController.w.addAll(arrayList);
        }
        ArrayList arrayList2 = (ArrayList) map.get(-1);
        if (arrayList2 != null) {
            int size = arrayList2.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList2.get(i);
                i++;
                Key key = (Key) obj;
                String str = ((ConstraintLayout.LayoutParams) motionController.b.getLayoutParams()).constraintTag;
                String str2 = key.c;
                if ((str2 == null || str == null) ? false : str.matches(str2)) {
                    motionController.addKey(key);
                }
            }
        }
    }

    public void addKey(Key key) {
        Integer numValueOf = Integer.valueOf(key.b);
        HashMap map = this.a;
        if (!map.containsKey(numValueOf)) {
            map.put(Integer.valueOf(key.b), new ArrayList());
        }
        ArrayList arrayList = (ArrayList) map.get(Integer.valueOf(key.b));
        if (arrayList != null) {
            arrayList.add(key);
        }
    }

    public ArrayList<Key> getKeyFramesForView(int i) {
        return (ArrayList) this.a.get(Integer.valueOf(i));
    }

    public Set<Integer> getKeys() {
        return this.a.keySet();
    }

    public KeyFrames() {
    }
}
