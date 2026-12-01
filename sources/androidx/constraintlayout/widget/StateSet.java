package androidx.constraintlayout.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.Log;
import android.util.SparseArray;
import android.util.Xml;
import defpackage.ay1;
import defpackage.by1;
import defpackage.gi1;
import java.io.IOException;
import java.util.ArrayList;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StateSet {
    public static final String TAG = "ConstraintLayoutStates";
    public final int a;
    public final SparseArray b = new SparseArray();

    public StateSet(Context context, XmlPullParser xmlPullParser) {
        this.a = -1;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlPullParser), gi1.StateSet);
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            if (index == gi1.StateSet_defaultState) {
                this.a = typedArrayObtainStyledAttributes.getResourceId(index, this.a);
            }
        }
        typedArrayObtainStyledAttributes.recycle();
        try {
            int eventType = xmlPullParser.getEventType();
            ay1 ay1Var = null;
            while (eventType != 1) {
                if (eventType == 2) {
                    String name = xmlPullParser.getName();
                    switch (name.hashCode()) {
                        case 80204913:
                            if (name.equals("State")) {
                                ay1Var = new ay1(context, xmlPullParser);
                                this.b.put(ay1Var.a, ay1Var);
                            }
                            break;
                        case 1301459538:
                            name.equals("LayoutDescription");
                            break;
                        case 1382829617:
                            name.equals("StateSet");
                            break;
                        case 1901439077:
                            if (name.equals("Variant")) {
                                by1 by1Var = new by1(context, xmlPullParser);
                                if (ay1Var != null) {
                                    ay1Var.b.add(by1Var);
                                }
                            }
                            break;
                    }
                } else if (eventType == 3 && "StateSet".equals(xmlPullParser.getName())) {
                    return;
                }
                eventType = xmlPullParser.next();
            }
        } catch (IOException e) {
            Log.e("ConstraintLayoutStates", "Error parsing XML resource", e);
        } catch (XmlPullParserException e2) {
            Log.e("ConstraintLayoutStates", "Error parsing XML resource", e2);
        }
    }

    public int convertToConstraintSet(int i, int i2, float f, float f2) {
        ay1 ay1Var = (ay1) this.b.get(i2);
        if (ay1Var == null) {
            return i2;
        }
        ArrayList arrayList = ay1Var.b;
        int i3 = ay1Var.c;
        int i4 = 0;
        if (f == -1.0f || f2 == -1.0f) {
            if (i3 != i) {
                int size = arrayList.size();
                while (i4 < size) {
                    Object obj = arrayList.get(i4);
                    i4++;
                    if (i == ((by1) obj).e) {
                    }
                }
                return i3;
            }
            return i;
        }
        int size2 = arrayList.size();
        by1 by1Var = null;
        while (i4 < size2) {
            Object obj2 = arrayList.get(i4);
            i4++;
            by1 by1Var2 = (by1) obj2;
            if (by1Var2.a(f, f2)) {
                if (i == by1Var2.e) {
                    return i;
                }
                by1Var = by1Var2;
            }
        }
        if (by1Var != null) {
            return by1Var.e;
        }
        return i3;
    }

    public boolean needsToChange(int i, float f, float f2) {
        if (-1 != i) {
            return true;
        }
        SparseArray sparseArray = this.b;
        return -1 != ((ay1) (i == -1 ? sparseArray.valueAt(0) : sparseArray.get(-1))).a(f, f2);
    }

    public int stateGetConstraintID(int i, int i2, int i3) {
        return updateConstraints(-1, i, i2, i3);
    }

    public int updateConstraints(int i, int i2, float f, float f2) {
        SparseArray sparseArray = this.b;
        if (i == i2) {
            ay1 ay1Var = i2 == -1 ? (ay1) sparseArray.valueAt(0) : (ay1) sparseArray.get(-1);
            if (ay1Var != null) {
                ArrayList arrayList = ay1Var.b;
                int iA = ay1Var.a(f, f2);
                if (i == iA) {
                    return i;
                }
                return iA == -1 ? ay1Var.c : ((by1) arrayList.get(iA)).e;
            }
        } else {
            ay1 ay1Var2 = (ay1) sparseArray.get(i2);
            if (ay1Var2 != null) {
                int iA2 = ay1Var2.a(f, f2);
                return iA2 == -1 ? ay1Var2.c : ((by1) ay1Var2.b.get(iA2)).e;
            }
        }
        return -1;
    }

    public void setOnConstraintsChanged(ConstraintsChangedListener constraintsChangedListener) {
    }
}
