package androidx.constraintlayout.widget;

import android.content.Context;
import android.content.res.XmlResourceParser;
import android.util.Log;
import android.util.SparseArray;
import defpackage.hr;
import defpackage.ir;
import java.io.IOException;
import java.util.ArrayList;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintLayoutStates {
    public static final String TAG = "ConstraintLayoutStates";
    public final ConstraintLayout a;
    public int b = -1;
    public int c = -1;
    public final SparseArray d = new SparseArray();
    public final SparseArray e = new SparseArray();
    public ConstraintsChangedListener f = null;

    public ConstraintLayoutStates(Context context, ConstraintLayout constraintLayout, int i) {
        String str;
        hr hrVar = null;
        this.a = constraintLayout;
        XmlResourceParser xml = context.getResources().getXml(i);
        try {
            for (int eventType = xml.getEventType(); eventType != 1; eventType = xml.next()) {
                if (eventType == 2) {
                    String name = xml.getName();
                    switch (name.hashCode()) {
                        case -1349929691:
                            if (name.equals("ConstraintSet")) {
                                a(context, xml);
                            }
                            break;
                        case 80204913:
                            if (name.equals("State")) {
                                hrVar = new hr(context, xml);
                                this.d.put(hrVar.a, hrVar);
                            }
                            break;
                        case 1382829617:
                            str = "StateSet";
                            name.equals(str);
                            break;
                        case 1657696882:
                            str = "layoutDescription";
                            name.equals(str);
                            break;
                        case 1901439077:
                            if (name.equals("Variant")) {
                                ir irVar = new ir(context, xml);
                                if (hrVar != null) {
                                    hrVar.b.add(irVar);
                                }
                            }
                            break;
                    }
                }
            }
        } catch (IOException e) {
            Log.e("ConstraintLayoutStates", "Error parsing resource: " + i, e);
        } catch (XmlPullParserException e2) {
            Log.e("ConstraintLayoutStates", "Error parsing resource: " + i, e2);
        }
    }

    public final void a(Context context, XmlResourceParser xmlResourceParser) {
        ConstraintSet constraintSet = new ConstraintSet();
        int attributeCount = xmlResourceParser.getAttributeCount();
        for (int i = 0; i < attributeCount; i++) {
            String attributeName = xmlResourceParser.getAttributeName(i);
            String attributeValue = xmlResourceParser.getAttributeValue(i);
            if (attributeName != null && attributeValue != null && "id".equals(attributeName)) {
                int identifier = attributeValue.contains("/") ? context.getResources().getIdentifier(attributeValue.substring(attributeValue.indexOf(47) + 1), "id", context.getPackageName()) : -1;
                if (identifier == -1) {
                    if (attributeValue.length() > 1) {
                        identifier = Integer.parseInt(attributeValue.substring(1));
                    } else {
                        Log.e("ConstraintLayoutStates", "error in parsing id");
                    }
                }
                constraintSet.load(context, xmlResourceParser);
                this.e.put(identifier, constraintSet);
                return;
            }
        }
    }

    public boolean needsToChange(int i, float f, float f2) {
        int i2 = this.b;
        if (i2 != i) {
            return true;
        }
        SparseArray sparseArray = this.d;
        hr hrVar = (hr) (i == -1 ? sparseArray.valueAt(0) : sparseArray.get(i2));
        int i3 = this.c;
        return (i3 == -1 || !((ir) hrVar.b.get(i3)).a(f, f2)) && this.c != hrVar.a(f, f2);
    }

    public void setOnConstraintsChanged(ConstraintsChangedListener constraintsChangedListener) {
        this.f = constraintsChangedListener;
    }

    public void updateConstraints(int i, float f, float f2) {
        int i2 = this.b;
        ConstraintLayout constraintLayout = this.a;
        SparseArray sparseArray = this.d;
        if (i2 == i) {
            hr hrVar = i == -1 ? (hr) sparseArray.valueAt(0) : (hr) sparseArray.get(i2);
            int i3 = this.c;
            if (i3 == -1 || !((ir) hrVar.b.get(i3)).a(f, f2)) {
                int iA = hrVar.a(f, f2);
                ArrayList arrayList = hrVar.b;
                if (this.c == iA) {
                    return;
                }
                ConstraintSet constraintSet = iA == -1 ? null : ((ir) arrayList.get(iA)).f;
                int i4 = iA == -1 ? hrVar.c : ((ir) arrayList.get(iA)).e;
                if (constraintSet == null) {
                    return;
                }
                this.c = iA;
                ConstraintsChangedListener constraintsChangedListener = this.f;
                if (constraintsChangedListener != null) {
                    constraintsChangedListener.preLayoutChange(-1, i4);
                }
                constraintSet.applyTo(constraintLayout);
                ConstraintsChangedListener constraintsChangedListener2 = this.f;
                if (constraintsChangedListener2 != null) {
                    constraintsChangedListener2.postLayoutChange(-1, i4);
                    return;
                }
                return;
            }
            return;
        }
        this.b = i;
        hr hrVar2 = (hr) sparseArray.get(i);
        int iA2 = hrVar2.a(f, f2);
        ArrayList arrayList2 = hrVar2.b;
        ConstraintSet constraintSet2 = iA2 == -1 ? hrVar2.d : ((ir) arrayList2.get(iA2)).f;
        int i5 = iA2 == -1 ? hrVar2.c : ((ir) arrayList2.get(iA2)).e;
        if (constraintSet2 == null) {
            Log.v("ConstraintLayoutStates", "NO Constraint set found ! id=" + i + ", dim =" + f + ", " + f2);
            return;
        }
        this.c = iA2;
        ConstraintsChangedListener constraintsChangedListener3 = this.f;
        if (constraintsChangedListener3 != null) {
            constraintsChangedListener3.preLayoutChange(i, i5);
        }
        constraintSet2.applyTo(constraintLayout);
        ConstraintsChangedListener constraintsChangedListener4 = this.f;
        if (constraintsChangedListener4 != null) {
            constraintsChangedListener4.postLayoutChange(i, i5);
        }
    }
}
