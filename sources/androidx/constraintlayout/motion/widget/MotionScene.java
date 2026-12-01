package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.RectF;
import android.util.Log;
import android.util.SparseArray;
import android.util.SparseIntArray;
import android.util.Xml;
import android.view.MotionEvent;
import android.view.View;
import android.view.animation.AccelerateDecelerateInterpolator;
import android.view.animation.AccelerateInterpolator;
import android.view.animation.AnimationUtils;
import android.view.animation.AnticipateInterpolator;
import android.view.animation.BounceInterpolator;
import android.view.animation.DecelerateInterpolator;
import android.view.animation.Interpolator;
import android.view.animation.OvershootInterpolator;
import androidx.constraintlayout.core.motion.utils.Easing;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.constraintlayout.widget.StateSet;
import defpackage.b2;
import defpackage.gi1;
import defpackage.jj1;
import defpackage.o11;
import defpackage.qf;
import defpackage.sg1;
import defpackage.v11;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import org.xmlpull.v1.XmlPullParser;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class MotionScene {
    public static final int LAYOUT_CALL_MEASURE = 2;
    public static final int LAYOUT_HONOR_REQUEST = 1;
    public static final int LAYOUT_IGNORE_REQUEST = 0;
    public static final int UNSET = -1;
    public final MotionLayout a;
    public final StateSet b;
    public Transition c;
    public boolean d;
    public final ArrayList e;
    public final Transition f;
    public final ArrayList g;
    public final SparseArray h;
    public final HashMap i;
    public final SparseIntArray j;
    public int k;
    public int l;
    public MotionEvent m;
    public boolean n;
    public boolean o;
    public MotionLayout.MotionTracker p;
    public boolean q;
    public final ViewTransitionController r;
    public float s;
    public float t;

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public MotionScene(Context context, MotionLayout motionLayout, int i) {
        Transition transition = null;
        this.b = null;
        this.c = null;
        this.d = false;
        ArrayList arrayList = new ArrayList();
        this.e = arrayList;
        this.f = null;
        this.g = new ArrayList();
        this.h = new SparseArray();
        this.i = new HashMap();
        this.j = new SparseIntArray();
        this.k = 400;
        this.l = 0;
        this.n = false;
        this.o = false;
        this.a = motionLayout;
        this.r = new ViewTransitionController(motionLayout);
        XmlResourceParser xml = context.getResources().getXml(i);
        try {
            for (int eventType = xml.getEventType(); eventType != 1; eventType = xml.next()) {
                if (eventType == 2) {
                    String name = xml.getName();
                    switch (name.hashCode()) {
                        case -1349929691:
                            if (name.equals("ConstraintSet")) {
                                g(context, xml);
                            }
                            break;
                        case -1239391468:
                            if (name.equals(ViewTransition.KEY_FRAME_SET_TAG)) {
                                KeyFrames keyFrames = new KeyFrames(context, xml);
                                if (transition != null) {
                                    transition.k.add(keyFrames);
                                }
                            }
                            break;
                        case -687739768:
                            if (name.equals("Include")) {
                                i(context, xml);
                            }
                            break;
                        case 61998586:
                            if (name.equals(ViewTransition.VIEW_TRANSITION_TAG)) {
                                this.r.add(new ViewTransition(context, xml));
                            }
                            break;
                        case 269306229:
                            if (name.equals("Transition")) {
                                transition = new Transition(this, context, xml);
                                boolean z = transition.b;
                                arrayList.add(transition);
                                if (this.c == null && !z) {
                                    this.c = transition;
                                    c cVar = transition.l;
                                    if (cVar != null) {
                                        cVar.c(this.q);
                                    }
                                }
                                if (z) {
                                    if (transition.c == -1) {
                                        this.f = transition;
                                    } else {
                                        this.g.add(transition);
                                    }
                                    arrayList.remove(transition);
                                }
                            }
                            break;
                        case 312750793:
                            if (name.equals("OnClick") && transition != null && !motionLayout.isInEditMode()) {
                                transition.addOnClick(context, xml);
                            }
                            break;
                        case 327855227:
                            if (name.equals("OnSwipe")) {
                                if (transition == null) {
                                    Log.v(TypedValues.MotionScene.NAME, " OnSwipe (" + context.getResources().getResourceEntryName(i) + ".xml:" + xml.getLineNumber() + ")");
                                }
                                if (transition != null) {
                                    transition.l = new c(context, motionLayout, xml);
                                }
                            }
                            break;
                        case 793277014:
                            if (name.equals(TypedValues.MotionScene.NAME)) {
                                j(context, xml);
                            }
                            break;
                        case 1382829617:
                            if (name.equals("StateSet")) {
                                this.b = new StateSet(context, xml);
                            }
                            break;
                        case 1942574248:
                            if (name.equals("include")) {
                                i(context, xml);
                            }
                            break;
                    }
                }
            }
        } catch (IOException e) {
            Log.e(TypedValues.MotionScene.NAME, "Error parsing resource: " + i, e);
        } catch (XmlPullParserException e2) {
            Log.e(TypedValues.MotionScene.NAME, "Error parsing resource: " + i, e2);
        }
        SparseArray sparseArray = this.h;
        int i2 = sg1.motion_base;
        sparseArray.put(i2, new ConstraintSet());
        this.i.put("motion_base", Integer.valueOf(i2));
    }

    public static int b(Context context, String str) {
        int identifier;
        if (str.contains("/")) {
            identifier = context.getResources().getIdentifier(str.substring(str.indexOf(47) + 1), "id", context.getPackageName());
        } else {
            identifier = -1;
        }
        if (identifier == -1) {
            if (str.length() > 1) {
                return Integer.parseInt(str.substring(1));
            }
            Log.e(TypedValues.MotionScene.NAME, "error in parsing id");
        }
        return identifier;
    }

    public static String stripID(String str) {
        if (str == null) {
            return "";
        }
        int iIndexOf = str.indexOf(47);
        return iIndexOf < 0 ? str : str.substring(iIndexOf + 1);
    }

    public final boolean a(MotionLayout motionLayout, int i) {
        Transition transition;
        int i2;
        int i3;
        if (this.p == null && !this.d) {
            ArrayList arrayList = this.e;
            int size = arrayList.size();
            int i4 = 0;
            while (i4 < size) {
                Object obj = arrayList.get(i4);
                i4++;
                Transition transition2 = (Transition) obj;
                if (transition2.n != 0 && ((transition = this.c) != transition2 || !transition.isTransitionFlag(2))) {
                    if (i == transition2.d && ((i3 = transition2.n) == 4 || i3 == 2)) {
                        v11 v11Var = v11.FINISHED;
                        motionLayout.setState(v11Var);
                        motionLayout.setTransition(transition2);
                        if (transition2.n == 4) {
                            motionLayout.transitionToEnd();
                            motionLayout.setState(v11.SETUP);
                            motionLayout.setState(v11.MOVING);
                            return true;
                        }
                        motionLayout.setProgress(1.0f);
                        motionLayout.j(true);
                        motionLayout.setState(v11.SETUP);
                        motionLayout.setState(v11.MOVING);
                        motionLayout.setState(v11Var);
                        motionLayout.o();
                        return true;
                    }
                    if (i == transition2.c && ((i2 = transition2.n) == 3 || i2 == 1)) {
                        v11 v11Var2 = v11.FINISHED;
                        motionLayout.setState(v11Var2);
                        motionLayout.setTransition(transition2);
                        if (transition2.n == 3) {
                            motionLayout.transitionToStart();
                            motionLayout.setState(v11.SETUP);
                            motionLayout.setState(v11.MOVING);
                            return true;
                        }
                        motionLayout.setProgress(qf.HUE_RED);
                        motionLayout.j(true);
                        motionLayout.setState(v11.SETUP);
                        motionLayout.setState(v11.MOVING);
                        motionLayout.setState(v11Var2);
                        motionLayout.o();
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public void addOnClickListeners(MotionLayout motionLayout, int i) {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            Transition transition = (Transition) obj;
            if (transition.m.size() > 0) {
                ArrayList arrayList2 = transition.m;
                int size2 = arrayList2.size();
                int i3 = 0;
                while (i3 < size2) {
                    Object obj2 = arrayList2.get(i3);
                    i3++;
                    ((Transition.TransitionOnClick) obj2).removeOnClickListeners(motionLayout);
                }
            }
        }
        ArrayList arrayList3 = this.g;
        int size3 = arrayList3.size();
        int i4 = 0;
        while (i4 < size3) {
            Object obj3 = arrayList3.get(i4);
            i4++;
            Transition transition2 = (Transition) obj3;
            if (transition2.m.size() > 0) {
                ArrayList arrayList4 = transition2.m;
                int size4 = arrayList4.size();
                int i5 = 0;
                while (i5 < size4) {
                    Object obj4 = arrayList4.get(i5);
                    i5++;
                    ((Transition.TransitionOnClick) obj4).removeOnClickListeners(motionLayout);
                }
            }
        }
        int size5 = arrayList.size();
        int i6 = 0;
        while (i6 < size5) {
            Object obj5 = arrayList.get(i6);
            i6++;
            Transition transition3 = (Transition) obj5;
            if (transition3.m.size() > 0) {
                ArrayList arrayList5 = transition3.m;
                int size6 = arrayList5.size();
                int i7 = 0;
                while (i7 < size6) {
                    Object obj6 = arrayList5.get(i7);
                    i7++;
                    ((Transition.TransitionOnClick) obj6).addOnClickListeners(motionLayout, i, transition3);
                }
            }
        }
        int size7 = arrayList3.size();
        int i8 = 0;
        while (i8 < size7) {
            Object obj7 = arrayList3.get(i8);
            i8++;
            Transition transition4 = (Transition) obj7;
            if (transition4.m.size() > 0) {
                ArrayList arrayList6 = transition4.m;
                int size8 = arrayList6.size();
                int i9 = 0;
                while (i9 < size8) {
                    Object obj8 = arrayList6.get(i9);
                    i9++;
                    ((Transition.TransitionOnClick) obj8).addOnClickListeners(motionLayout, i, transition4);
                }
            }
        }
    }

    public void addTransition(Transition transition) {
        int iC = c(transition);
        ArrayList arrayList = this.e;
        if (iC == -1) {
            arrayList.add(transition);
        } else {
            arrayList.set(iC, transition);
        }
    }

    public boolean applyViewTransition(int i, MotionController motionController) {
        ArrayList arrayList = this.r.b;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            ViewTransition viewTransition = (ViewTransition) obj;
            if (viewTransition.a == i) {
                viewTransition.f.addAllFrames(motionController);
                return true;
            }
        }
        return false;
    }

    public Transition bestTransitionFor(int i, float f, float f2, MotionEvent motionEvent) {
        c cVar;
        if (i == -1) {
            return this.c;
        }
        List<Transition> transitionsWithState = getTransitionsWithState(i);
        RectF rectF = new RectF();
        float f3 = qf.HUE_RED;
        Transition transition = null;
        for (Transition transition2 : transitionsWithState) {
            if (!transition2.o && (cVar = transition2.l) != null) {
                cVar.c(this.q);
                c cVar2 = transition2.l;
                MotionLayout motionLayout = this.a;
                RectF rectFB = cVar2.b(motionLayout, rectF);
                if (rectFB == null || motionEvent == null || rectFB.contains(motionEvent.getX(), motionEvent.getY())) {
                    RectF rectFA = transition2.l.a(motionLayout, rectF);
                    if (rectFA == null || motionEvent == null || rectFA.contains(motionEvent.getX(), motionEvent.getY())) {
                        c cVar3 = transition2.l;
                        float fAtan2 = (cVar3.l * f2) + (cVar3.k * f);
                        if (cVar3.j && motionEvent != null) {
                            float x = motionEvent.getX();
                            transition2.l.getClass();
                            float f4 = x - 0.5f;
                            float y = motionEvent.getY();
                            transition2.l.getClass();
                            float f5 = y - 0.5f;
                            fAtan2 = ((float) (Math.atan2(f2 + f5, f + f4) - Math.atan2(f4, f5))) * 10.0f;
                        }
                        float f6 = fAtan2 * (transition2.c == i ? -1.0f : 1.1f);
                        if (f6 > f3) {
                            transition = transition2;
                            f3 = f6;
                        }
                    }
                }
            }
        }
        return transition;
    }

    public final int c(Transition transition) {
        int i = transition.a;
        if (i == -1) {
            jj1.h("The transition must have an id");
            return 0;
        }
        int i2 = 0;
        while (true) {
            ArrayList arrayList = this.e;
            if (i2 >= arrayList.size()) {
                return -1;
            }
            if (((Transition) arrayList.get(i2)).a == i) {
                return i2;
            }
            i2++;
        }
    }

    public final Key d(int i, int i2, int i3) {
        Transition transition = this.c;
        if (transition == null) {
            return null;
        }
        ArrayList arrayList = transition.k;
        int size = arrayList.size();
        int i4 = 0;
        while (i4 < size) {
            Object obj = arrayList.get(i4);
            i4++;
            KeyFrames keyFrames = (KeyFrames) obj;
            for (Integer num : keyFrames.getKeys()) {
                if (i2 == num.intValue()) {
                    ArrayList<Key> keyFramesForView = keyFrames.getKeyFramesForView(num.intValue());
                    int size2 = keyFramesForView.size();
                    int i5 = 0;
                    while (i5 < size2) {
                        Key key = keyFramesForView.get(i5);
                        i5++;
                        Key key2 = key;
                        if (key2.a == i3 && key2.mType == i) {
                            return key2;
                        }
                    }
                }
            }
        }
        return null;
    }

    public void disableAutoTransition(boolean z) {
        this.d = z;
    }

    public final float e() {
        c cVar;
        Transition transition = this.c;
        return (transition == null || (cVar = transition.l) == null) ? qf.HUE_RED : cVar.t;
    }

    public void enableViewTransition(int i, boolean z) {
        ArrayList arrayList = this.r.b;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            ViewTransition viewTransition = (ViewTransition) obj;
            if (viewTransition.a == i) {
                viewTransition.c = !z;
                return;
            }
        }
    }

    public final int f() {
        Transition transition = this.c;
        if (transition == null) {
            return -1;
        }
        return transition.d;
    }

    public final int g(Context context, XmlResourceParser xmlResourceParser) {
        ConstraintSet constraintSet = new ConstraintSet();
        constraintSet.setForceId(false);
        int attributeCount = xmlResourceParser.getAttributeCount();
        int iB = -1;
        int iB2 = -1;
        for (int i = 0; i < attributeCount; i++) {
            String attributeName = xmlResourceParser.getAttributeName(i);
            String attributeValue = xmlResourceParser.getAttributeValue(i);
            attributeName.getClass();
            switch (attributeName) {
                case "deriveConstraintsFrom":
                    iB2 = b(context, attributeValue);
                    break;
                case "constraintRotate":
                    try {
                        constraintSet.mRotate = Integer.parseInt(attributeValue);
                        break;
                    } catch (NumberFormatException unused) {
                        attributeValue.getClass();
                        switch (attributeValue) {
                            case "x_left":
                                constraintSet.mRotate = 4;
                                break;
                            case "left":
                                constraintSet.mRotate = 2;
                                break;
                            case "none":
                                constraintSet.mRotate = 0;
                                break;
                            case "right":
                                constraintSet.mRotate = 1;
                                break;
                            case "x_right":
                                constraintSet.mRotate = 3;
                                break;
                        }
                    }
                    break;
                case "id":
                    iB = b(context, attributeValue);
                    this.i.put(stripID(attributeValue), Integer.valueOf(iB));
                    constraintSet.mIdString = Debug.getName(context, iB);
                    break;
                case "stateLabels":
                    constraintSet.setStateLabels(attributeValue);
                    break;
            }
        }
        if (iB != -1) {
            if (this.a.L != 0) {
                constraintSet.setValidateOnParse(true);
            }
            constraintSet.load(context, xmlResourceParser);
            if (iB2 != -1) {
                this.j.put(iB, iB2);
            }
            this.h.put(iB, constraintSet);
        }
        return iB;
    }

    public int gatPathMotionArc() {
        Transition transition = this.c;
        if (transition != null) {
            return transition.p;
        }
        return -1;
    }

    public ConstraintSet getConstraintSet(int i, int i2, int i3) {
        int iStateGetConstraintID;
        StateSet stateSet = this.b;
        if (stateSet != null && (iStateGetConstraintID = stateSet.stateGetConstraintID(i, i2, i3)) != -1) {
            i = iStateGetConstraintID;
        }
        SparseArray sparseArray = this.h;
        if (sparseArray.get(i) != null) {
            return (ConstraintSet) sparseArray.get(i);
        }
        Log.e(TypedValues.MotionScene.NAME, "Warning could not find ConstraintSet id/" + Debug.getName(this.a.getContext(), i) + " In MotionScene");
        return (ConstraintSet) sparseArray.get(sparseArray.keyAt(0));
    }

    public int[] getConstraintSetIds() {
        SparseArray sparseArray = this.h;
        int size = sparseArray.size();
        int[] iArr = new int[size];
        for (int i = 0; i < size; i++) {
            iArr[i] = sparseArray.keyAt(i);
        }
        return iArr;
    }

    public ArrayList<Transition> getDefinedTransitions() {
        return this.e;
    }

    public int getDuration() {
        Transition transition = this.c;
        return transition != null ? transition.h : this.k;
    }

    public Interpolator getInterpolator() {
        Transition transition = this.c;
        int i = transition.e;
        if (i == -2) {
            return AnimationUtils.loadInterpolator(this.a.getContext(), this.c.g);
        }
        if (i == -1) {
            return new o11(Easing.getInterpolator(transition.f), (byte) 1);
        }
        if (i == 0) {
            return new AccelerateDecelerateInterpolator();
        }
        if (i == 1) {
            return new AccelerateInterpolator();
        }
        if (i == 2) {
            return new DecelerateInterpolator();
        }
        if (i == 4) {
            return new BounceInterpolator();
        }
        if (i == 5) {
            return new OvershootInterpolator();
        }
        if (i != 6) {
            return null;
        }
        return new AnticipateInterpolator();
    }

    public void getKeyFrames(MotionController motionController) {
        Transition transition = this.c;
        int i = 0;
        if (transition != null) {
            ArrayList arrayList = transition.k;
            int size = arrayList.size();
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                ((KeyFrames) obj).addFrames(motionController);
            }
            return;
        }
        Transition transition2 = this.f;
        if (transition2 != null) {
            ArrayList arrayList2 = transition2.k;
            int size2 = arrayList2.size();
            while (i < size2) {
                Object obj2 = arrayList2.get(i);
                i++;
                ((KeyFrames) obj2).addFrames(motionController);
            }
        }
    }

    public int[] getMatchingStateLabels(String... strArr) {
        SparseArray sparseArray = this.h;
        int size = sparseArray.size();
        int[] iArr = new int[size];
        int i = 0;
        for (int i2 = 0; i2 < size; i2++) {
            ConstraintSet constraintSet = (ConstraintSet) sparseArray.valueAt(i2);
            int iKeyAt = sparseArray.keyAt(i2);
            if (constraintSet.matchesLabels(strArr)) {
                constraintSet.getStateLabels();
                iArr[i] = iKeyAt;
                i++;
            }
        }
        return Arrays.copyOf(iArr, i);
    }

    public float getPathPercent(View view, int i) {
        return qf.HUE_RED;
    }

    public float getStaggered() {
        Transition transition = this.c;
        return transition != null ? transition.i : qf.HUE_RED;
    }

    public Transition getTransitionById(int i) {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            Transition transition = (Transition) obj;
            if (transition.a == i) {
                return transition;
            }
        }
        return null;
    }

    public List<Transition> getTransitionsWithState(int i) {
        int iStateGetConstraintID;
        StateSet stateSet = this.b;
        if (stateSet != null && (iStateGetConstraintID = stateSet.stateGetConstraintID(i, -1, -1)) != -1) {
            i = iStateGetConstraintID;
        }
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = this.e;
        int size = arrayList2.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList2.get(i2);
            i2++;
            Transition transition = (Transition) obj;
            if (transition.d == i || transition.c == i) {
                arrayList.add(transition);
            }
        }
        return arrayList;
    }

    public final int h(Context context, int i) {
        XmlResourceParser xml = context.getResources().getXml(i);
        try {
            for (int eventType = xml.getEventType(); eventType != 1; eventType = xml.next()) {
                String name = xml.getName();
                if (2 == eventType && "ConstraintSet".equals(name)) {
                    return g(context, xml);
                }
            }
            return -1;
        } catch (IOException e) {
            Log.e(TypedValues.MotionScene.NAME, "Error parsing resource: " + i, e);
            return -1;
        } catch (XmlPullParserException e2) {
            Log.e(TypedValues.MotionScene.NAME, "Error parsing resource: " + i, e2);
            return -1;
        }
    }

    public final void i(Context context, XmlResourceParser xmlResourceParser) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlResourceParser), gi1.include);
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            if (index == gi1.include_constraintSet) {
                h(context, typedArrayObtainStyledAttributes.getResourceId(index, -1));
            }
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public boolean isViewTransitionEnabled(int i) {
        ArrayList arrayList = this.r.b;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj = arrayList.get(i2);
            i2++;
            ViewTransition viewTransition = (ViewTransition) obj;
            if (viewTransition.a == i) {
                return !viewTransition.c;
            }
        }
        return false;
    }

    public final void j(Context context, XmlResourceParser xmlResourceParser) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlResourceParser), gi1.MotionScene);
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            if (index == gi1.MotionScene_defaultDuration) {
                int i2 = typedArrayObtainStyledAttributes.getInt(index, this.k);
                this.k = i2;
                if (i2 < 8) {
                    this.k = 8;
                }
            } else if (index == gi1.MotionScene_layoutDuringTransition) {
                this.l = typedArrayObtainStyledAttributes.getInteger(index, 0);
            }
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public final void k(MotionLayout motionLayout, int i) {
        SparseArray sparseArray = this.h;
        ConstraintSet constraintSet = (ConstraintSet) sparseArray.get(i);
        constraintSet.derivedState = constraintSet.mIdString;
        int i2 = this.j.get(i);
        if (i2 > 0) {
            k(motionLayout, i2);
            ConstraintSet constraintSet2 = (ConstraintSet) sparseArray.get(i2);
            if (constraintSet2 == null) {
                Log.e(TypedValues.MotionScene.NAME, "ERROR! invalid deriveConstraintsFrom: @id/" + Debug.getName(this.a.getContext(), i2));
                return;
            } else {
                constraintSet.derivedState += "/" + constraintSet2.derivedState;
                constraintSet.readFallback(constraintSet2);
            }
        } else {
            constraintSet.derivedState = b2.s(new StringBuilder(), constraintSet.derivedState, "  layout");
            constraintSet.readFallback(motionLayout);
        }
        constraintSet.applyDeltaFrom(constraintSet);
    }

    public final void l(MotionLayout motionLayout) {
        int i = 0;
        while (true) {
            SparseArray sparseArray = this.h;
            if (i >= sparseArray.size()) {
                return;
            }
            int iKeyAt = sparseArray.keyAt(i);
            SparseIntArray sparseIntArray = this.j;
            int i2 = sparseIntArray.get(iKeyAt);
            int size = sparseIntArray.size();
            while (i2 > 0) {
                if (i2 != iKeyAt) {
                    int i3 = size - 1;
                    if (size >= 0) {
                        i2 = sparseIntArray.get(i2);
                        size = i3;
                    }
                }
                Log.e(TypedValues.MotionScene.NAME, "Cannot be derived from yourself");
                return;
            }
            k(motionLayout, iKeyAt);
            i++;
        }
    }

    public int lookUpConstraintId(String str) {
        Integer num = (Integer) this.i.get(str);
        if (num == null) {
            return 0;
        }
        return num.intValue();
    }

    public String lookUpConstraintName(int i) {
        for (Map.Entry entry : this.i.entrySet()) {
            Integer num = (Integer) entry.getValue();
            if (num != null && num.intValue() == i) {
                return (String) entry.getKey();
            }
        }
        return null;
    }

    public final boolean m() {
        ArrayList arrayList = this.e;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            if (((Transition) obj).l != null) {
                return true;
            }
        }
        Transition transition = this.c;
        return (transition == null || transition.l == null) ? false : true;
    }

    public void removeTransition(Transition transition) {
        int iC = c(transition);
        if (iC != -1) {
            this.e.remove(iC);
        }
    }

    public void setConstraintSet(int i, ConstraintSet constraintSet) {
        this.h.put(i, constraintSet);
    }

    public void setDuration(int i) {
        Transition transition = this.c;
        if (transition != null) {
            transition.setDuration(i);
        } else {
            this.k = i;
        }
    }

    public void setKeyframe(View view, int i, String str, Object obj) {
        Transition transition = this.c;
        if (transition == null) {
            return;
        }
        ArrayList arrayList = transition.k;
        int size = arrayList.size();
        int i2 = 0;
        while (i2 < size) {
            Object obj2 = arrayList.get(i2);
            i2++;
            ArrayList<Key> keyFramesForView = ((KeyFrames) obj2).getKeyFramesForView(view.getId());
            int size2 = keyFramesForView.size();
            int i3 = 0;
            while (i3 < size2) {
                Key key = keyFramesForView.get(i3);
                i3++;
                if (key.a == i && obj != null) {
                }
            }
        }
    }

    public void setRtl(boolean z) {
        c cVar;
        this.q = z;
        Transition transition = this.c;
        if (transition == null || (cVar = transition.l) == null) {
            return;
        }
        cVar.c(z);
    }

    /* JADX WARN: Code duplicated, block: B:22:0x002f  */
    /* JADX WARN: Code duplicated, block: B:31:0x004b  */
    /* JADX WARN: Code duplicated, block: B:35:0x005b  */
    /* JADX WARN: Code duplicated, block: B:40:0x0074  */
    /* JADX WARN: Code duplicated, block: B:43:0x0051 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:51:0x0067 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:53:0x0059 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:55:? A[RETURN, SYNTHETIC] */
    public void setTransition(int i, int i2) {
        int iStateGetConstraintID;
        int iStateGetConstraintID2;
        Transition transition;
        ArrayList arrayList;
        int size;
        int i3;
        int i4;
        ArrayList arrayList2;
        int size2;
        Transition transition2;
        Transition transition3;
        Transition transition4;
        Transition transition5;
        int i5;
        c cVar;
        StateSet stateSet = this.b;
        if (stateSet != null) {
            iStateGetConstraintID = stateSet.stateGetConstraintID(i, -1, -1);
            if (iStateGetConstraintID == -1) {
                iStateGetConstraintID = i;
            }
            iStateGetConstraintID2 = stateSet.stateGetConstraintID(i2, -1, -1);
            if (iStateGetConstraintID2 == -1) {
            }
            transition = this.c;
            if (transition == null && transition.c == i2 && transition.d == i) {
                return;
            }
            arrayList = this.e;
            size = arrayList.size();
            i3 = 0;
            i4 = 0;
            while (true) {
                if (i4 < size) {
                    arrayList2 = this.g;
                    size2 = arrayList2.size();
                    transition2 = this.f;
                    while (i3 < size2) {
                        Object obj = arrayList2.get(i3);
                        i3++;
                        transition4 = (Transition) obj;
                        if (transition4.c == i2) {
                            transition2 = transition4;
                        }
                    }
                    transition3 = new Transition(this, transition2);
                    transition3.d = iStateGetConstraintID;
                    transition3.c = iStateGetConstraintID2;
                    if (iStateGetConstraintID != -1) {
                        arrayList.add(transition3);
                    }
                    this.c = transition3;
                    return;
                }
                Object obj2 = arrayList.get(i4);
                i4++;
                transition5 = (Transition) obj2;
                i5 = transition5.c;
                if ((i5 != iStateGetConstraintID2 && transition5.d == iStateGetConstraintID) || (i5 == i2 && transition5.d == i)) {
                    break;
                }
            }
            this.c = transition5;
            cVar = transition5.l;
            if (cVar != null) {
                cVar.c(this.q);
            }
        }
        iStateGetConstraintID = i;
        iStateGetConstraintID2 = i2;
        transition = this.c;
        if (transition == null) {
        }
        arrayList = this.e;
        size = arrayList.size();
        i3 = 0;
        i4 = 0;
        while (true) {
            if (i4 < size) {
                arrayList2 = this.g;
                size2 = arrayList2.size();
                transition2 = this.f;
                while (i3 < size2) {
                    Object obj3 = arrayList2.get(i3);
                    i3++;
                    transition4 = (Transition) obj3;
                    if (transition4.c == i2) {
                        transition2 = transition4;
                    }
                }
                transition3 = new Transition(this, transition2);
                transition3.d = iStateGetConstraintID;
                transition3.c = iStateGetConstraintID2;
                if (iStateGetConstraintID != -1) {
                    arrayList.add(transition3);
                }
                this.c = transition3;
                return;
            }
            Object obj4 = arrayList.get(i4);
            i4++;
            transition5 = (Transition) obj4;
            i5 = transition5.c;
            if (i5 != iStateGetConstraintID2) {
            }
        }
        this.c = transition5;
        cVar = transition5.l;
        if (cVar != null) {
            cVar.c(this.q);
        }
    }

    public boolean validateLayout(MotionLayout motionLayout) {
        return motionLayout == this.a && motionLayout.r == this;
    }

    public void viewTransition(int i, View... viewArr) {
        ViewTransitionController viewTransitionController = this.r;
        String str = viewTransitionController.d;
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = viewTransitionController.b;
        int size = arrayList2.size();
        ViewTransition viewTransition = null;
        int i2 = 0;
        while (i2 < size) {
            int i3 = i2 + 1;
            ViewTransition viewTransition2 = (ViewTransition) arrayList2.get(i2);
            if (viewTransition2.a == i) {
                for (View view : viewArr) {
                    if (viewTransition2.b(view)) {
                        arrayList.add(view);
                    }
                }
                if (arrayList.isEmpty()) {
                    viewTransition = viewTransition2;
                } else {
                    View[] viewArr2 = (View[]) arrayList.toArray(new View[0]);
                    MotionLayout motionLayout = viewTransitionController.a;
                    viewTransition = viewTransition2;
                    int currentState = motionLayout.getCurrentState();
                    if (viewTransition.e == 2) {
                        viewTransition.a(viewTransitionController, viewTransitionController.a, currentState, null, viewArr2);
                    } else if (currentState == -1) {
                        Log.w(str, "No support for ViewTransition within transition yet. Currently: ".concat(motionLayout.toString()));
                    } else {
                        ConstraintSet constraintSet = motionLayout.getConstraintSet(currentState);
                        if (constraintSet != null) {
                            viewTransition.a(viewTransitionController, viewTransitionController.a, currentState, constraintSet, viewArr2);
                        }
                    }
                    arrayList.clear();
                }
            }
            i2 = i3;
        }
        if (viewTransition == null) {
            Log.e(str, " Could not find ViewTransition");
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Transition {
        public static final int AUTO_ANIMATE_TO_END = 4;
        public static final int AUTO_ANIMATE_TO_START = 3;
        public static final int AUTO_JUMP_TO_END = 2;
        public static final int AUTO_JUMP_TO_START = 1;
        public static final int AUTO_NONE = 0;
        public static final int INTERPOLATE_ANTICIPATE = 6;
        public static final int INTERPOLATE_BOUNCE = 4;
        public static final int INTERPOLATE_EASE_IN = 1;
        public static final int INTERPOLATE_EASE_IN_OUT = 0;
        public static final int INTERPOLATE_EASE_OUT = 2;
        public static final int INTERPOLATE_LINEAR = 3;
        public static final int INTERPOLATE_OVERSHOOT = 5;
        public static final int INTERPOLATE_REFERENCE_ID = -2;
        public static final int INTERPOLATE_SPLINE_STRING = -1;
        public final int a;
        public final boolean b;
        public int c;
        public int d;
        public int e;
        public String f;
        public int g;
        public int h;
        public float i;
        public final MotionScene j;
        public final ArrayList k;
        public c l;
        public final ArrayList m;
        public int n;
        public boolean o;
        public int p;
        public int q;
        public int r;

        public Transition(MotionScene motionScene, Context context, XmlPullParser xmlPullParser) {
            this.a = -1;
            this.b = false;
            this.c = -1;
            this.d = -1;
            this.e = 0;
            this.f = null;
            this.g = -1;
            this.h = 400;
            this.i = qf.HUE_RED;
            this.k = new ArrayList();
            this.l = null;
            this.m = new ArrayList();
            this.n = 0;
            this.o = false;
            this.p = -1;
            this.q = 0;
            this.r = 0;
            int i = motionScene.k;
            SparseArray sparseArray = motionScene.h;
            this.h = i;
            this.q = motionScene.l;
            this.j = motionScene;
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlPullParser), gi1.Transition);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i2 = 0; i2 < indexCount; i2++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i2);
                if (index == gi1.Transition_constraintSetEnd) {
                    this.c = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                    String resourceTypeName = context.getResources().getResourceTypeName(this.c);
                    if ("layout".equals(resourceTypeName)) {
                        ConstraintSet constraintSet = new ConstraintSet();
                        constraintSet.load(context, this.c);
                        sparseArray.append(this.c, constraintSet);
                    } else if ("xml".equals(resourceTypeName)) {
                        this.c = motionScene.h(context, this.c);
                    }
                } else if (index == gi1.Transition_constraintSetStart) {
                    this.d = typedArrayObtainStyledAttributes.getResourceId(index, this.d);
                    String resourceTypeName2 = context.getResources().getResourceTypeName(this.d);
                    if ("layout".equals(resourceTypeName2)) {
                        ConstraintSet constraintSet2 = new ConstraintSet();
                        constraintSet2.load(context, this.d);
                        sparseArray.append(this.d, constraintSet2);
                    } else if ("xml".equals(resourceTypeName2)) {
                        this.d = motionScene.h(context, this.d);
                    }
                } else if (index == gi1.Transition_motionInterpolator) {
                    int i3 = typedArrayObtainStyledAttributes.peekValue(index).type;
                    if (i3 == 1) {
                        int resourceId = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                        this.g = resourceId;
                        if (resourceId != -1) {
                            this.e = -2;
                        }
                    } else if (i3 == 3) {
                        String string = typedArrayObtainStyledAttributes.getString(index);
                        this.f = string;
                        if (string != null) {
                            if (string.indexOf("/") > 0) {
                                this.g = typedArrayObtainStyledAttributes.getResourceId(index, -1);
                                this.e = -2;
                            } else {
                                this.e = -1;
                            }
                        }
                    } else {
                        this.e = typedArrayObtainStyledAttributes.getInteger(index, this.e);
                    }
                } else if (index == gi1.Transition_duration) {
                    int i4 = typedArrayObtainStyledAttributes.getInt(index, this.h);
                    this.h = i4;
                    if (i4 < 8) {
                        this.h = 8;
                    }
                } else if (index == gi1.Transition_staggered) {
                    this.i = typedArrayObtainStyledAttributes.getFloat(index, this.i);
                } else if (index == gi1.Transition_autoTransition) {
                    this.n = typedArrayObtainStyledAttributes.getInteger(index, this.n);
                } else if (index == gi1.Transition_android_id) {
                    this.a = typedArrayObtainStyledAttributes.getResourceId(index, this.a);
                } else if (index == gi1.Transition_transitionDisable) {
                    this.o = typedArrayObtainStyledAttributes.getBoolean(index, this.o);
                } else if (index == gi1.Transition_pathMotionArc) {
                    this.p = typedArrayObtainStyledAttributes.getInteger(index, -1);
                } else if (index == gi1.Transition_layoutDuringTransition) {
                    this.q = typedArrayObtainStyledAttributes.getInteger(index, 0);
                } else if (index == gi1.Transition_transitionFlags) {
                    this.r = typedArrayObtainStyledAttributes.getInteger(index, 0);
                }
            }
            if (this.d == -1) {
                this.b = true;
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public void addKeyFrame(KeyFrames keyFrames) {
            this.k.add(keyFrames);
        }

        public void addOnClick(int i, int i2) {
            ArrayList arrayList = this.m;
            int size = arrayList.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayList.get(i3);
                i3++;
                TransitionOnClick transitionOnClick = (TransitionOnClick) obj;
                if (transitionOnClick.b == i) {
                    transitionOnClick.c = i2;
                    return;
                }
            }
            arrayList.add(new TransitionOnClick(this, i, i2));
        }

        public String debugString(Context context) {
            String resourceEntryName = this.d == -1 ? "null" : context.getResources().getResourceEntryName(this.d);
            if (this.c == -1) {
                return resourceEntryName + " -> null";
            }
            return resourceEntryName + " -> " + context.getResources().getResourceEntryName(this.c);
        }

        public int getAutoTransition() {
            return this.n;
        }

        public int getDuration() {
            return this.h;
        }

        public int getEndConstraintSetId() {
            return this.c;
        }

        public int getId() {
            return this.a;
        }

        public List<KeyFrames> getKeyFrameList() {
            return this.k;
        }

        public int getLayoutDuringTransition() {
            return this.q;
        }

        public List<TransitionOnClick> getOnClickList() {
            return this.m;
        }

        public int getPathMotionArc() {
            return this.p;
        }

        public float getStagger() {
            return this.i;
        }

        public int getStartConstraintSetId() {
            return this.d;
        }

        public c getTouchResponse() {
            return this.l;
        }

        public boolean isEnabled() {
            return !this.o;
        }

        public boolean isTransitionFlag(int i) {
            return (this.r & i) != 0;
        }

        public void removeOnClick(int i) {
            TransitionOnClick transitionOnClick;
            ArrayList arrayList = this.m;
            int size = arrayList.size();
            int i2 = 0;
            do {
                if (i2 >= size) {
                    transitionOnClick = null;
                    break;
                } else {
                    Object obj = arrayList.get(i2);
                    i2++;
                    transitionOnClick = (TransitionOnClick) obj;
                }
            } while (transitionOnClick.b != i);
            if (transitionOnClick != null) {
                arrayList.remove(transitionOnClick);
            }
        }

        public void setAutoTransition(int i) {
            this.n = i;
        }

        public void setDuration(int i) {
            this.h = Math.max(i, 8);
        }

        public void setEnabled(boolean z) {
            this.o = !z;
        }

        public void setInterpolatorInfo(int i, String str, int i2) {
            this.e = i;
            this.f = str;
            this.g = i2;
        }

        public void setLayoutDuringTransition(int i) {
            this.q = i;
        }

        public void setOnSwipe(OnSwipe onSwipe) {
            this.l = onSwipe == null ? null : new c(this.j.a, onSwipe);
        }

        public void setOnTouchUp(int i) {
            c touchResponse = getTouchResponse();
            if (touchResponse != null) {
                touchResponse.c = i;
            }
        }

        public void setPathMotionArc(int i) {
            this.p = i;
        }

        public void setStagger(float f) {
            this.i = f;
        }

        public void setTransitionFlag(int i) {
            this.r = i;
        }

        public void addOnClick(Context context, XmlPullParser xmlPullParser) {
            this.m.add(new TransitionOnClick(context, this, xmlPullParser));
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class TransitionOnClick implements View.OnClickListener {
            public static final int ANIM_TOGGLE = 17;
            public static final int ANIM_TO_END = 1;
            public static final int ANIM_TO_START = 16;
            public static final int JUMP_TO_END = 256;
            public static final int JUMP_TO_START = 4096;
            public final Transition a;
            public final int b;
            public int c;

            public TransitionOnClick(Context context, Transition transition, XmlPullParser xmlPullParser) {
                this.b = -1;
                this.c = 17;
                this.a = transition;
                TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(Xml.asAttributeSet(xmlPullParser), gi1.OnClick);
                int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
                for (int i = 0; i < indexCount; i++) {
                    int index = typedArrayObtainStyledAttributes.getIndex(i);
                    if (index == gi1.OnClick_targetId) {
                        this.b = typedArrayObtainStyledAttributes.getResourceId(index, this.b);
                    } else if (index == gi1.OnClick_clickAction) {
                        this.c = typedArrayObtainStyledAttributes.getInt(index, this.c);
                    }
                }
                typedArrayObtainStyledAttributes.recycle();
            }

            public void addOnClickListeners(MotionLayout motionLayout, int i, Transition transition) {
                int i2 = this.b;
                View viewFindViewById = motionLayout;
                if (i2 != -1) {
                    viewFindViewById = motionLayout.findViewById(i2);
                }
                if (viewFindViewById == null) {
                    Log.e(TypedValues.MotionScene.NAME, "OnClick could not find id " + i2);
                    return;
                }
                int i3 = transition.d;
                int i4 = transition.c;
                if (i3 == -1) {
                    viewFindViewById.setOnClickListener(this);
                    return;
                }
                int i5 = this.c;
                boolean z = false;
                boolean z2 = ((i5 & 1) != 0 && i == i3) | ((i5 & 1) != 0 && i == i3) | ((i5 & 256) != 0 && i == i3) | ((i5 & 16) != 0 && i == i4);
                if ((i5 & 4096) != 0 && i == i4) {
                    z = true;
                }
                if (z2 || z) {
                    viewFindViewById.setOnClickListener(this);
                }
            }

            @Override // android.view.View.OnClickListener
            public void onClick(View view) {
                Transition transition = this.a;
                MotionLayout motionLayout = transition.j.a;
                if (motionLayout.isInteractionEnabled()) {
                    if (transition.d == -1) {
                        int currentState = motionLayout.getCurrentState();
                        if (currentState == -1) {
                            motionLayout.transitionToState(transition.c);
                            return;
                        }
                        Transition transition2 = new Transition(transition.j, transition);
                        transition2.d = currentState;
                        transition2.c = transition.c;
                        motionLayout.setTransition(transition2);
                        motionLayout.transitionToEnd();
                        return;
                    }
                    Transition transition3 = transition.j.c;
                    int i = this.c;
                    boolean z = false;
                    boolean z2 = ((i & 1) == 0 && (i & 256) == 0) ? false : true;
                    boolean z3 = ((i & 16) == 0 && (i & 4096) == 0) ? false : true;
                    if (z2 && z3) {
                        if (transition3 != transition) {
                            motionLayout.setTransition(transition);
                        }
                        if (motionLayout.getCurrentState() != motionLayout.getEndState() && motionLayout.getProgress() <= 0.5f) {
                            z3 = false;
                            z = z2;
                        }
                    } else {
                        z = z2;
                    }
                    if (transition != transition3) {
                        int i2 = transition.c;
                        int i3 = transition.d;
                        int i4 = motionLayout.w;
                        if (i3 == -1) {
                            if (i4 == i2) {
                                return;
                            }
                        } else if (i4 != i3 && i4 != i2) {
                            return;
                        }
                    }
                    if (z && (this.c & 1) != 0) {
                        motionLayout.setTransition(transition);
                        motionLayout.transitionToEnd();
                        return;
                    }
                    if (z3 && (this.c & 16) != 0) {
                        motionLayout.setTransition(transition);
                        motionLayout.transitionToStart();
                    } else if (z && (this.c & 256) != 0) {
                        motionLayout.setTransition(transition);
                        motionLayout.setProgress(1.0f);
                    } else {
                        if (!z3 || (this.c & 4096) == 0) {
                            return;
                        }
                        motionLayout.setTransition(transition);
                        motionLayout.setProgress(qf.HUE_RED);
                    }
                }
            }

            public void removeOnClickListeners(MotionLayout motionLayout) {
                int i = this.b;
                if (i == -1) {
                    return;
                }
                View viewFindViewById = motionLayout.findViewById(i);
                if (viewFindViewById != null) {
                    viewFindViewById.setOnClickListener(null);
                    return;
                }
                Log.e(TypedValues.MotionScene.NAME, " (*)  could not find id " + i);
            }

            public TransitionOnClick(Transition transition, int i, int i2) {
                this.a = transition;
                this.b = i;
                this.c = i2;
            }
        }

        public Transition(int i, MotionScene motionScene, int i2, int i3) {
            this.a = -1;
            this.b = false;
            this.c = -1;
            this.d = -1;
            this.e = 0;
            this.f = null;
            this.g = -1;
            this.h = 400;
            this.i = qf.HUE_RED;
            this.k = new ArrayList();
            this.l = null;
            this.m = new ArrayList();
            this.n = 0;
            this.o = false;
            this.p = -1;
            this.q = 0;
            this.r = 0;
            this.a = i;
            this.j = motionScene;
            this.d = i2;
            this.c = i3;
            this.h = motionScene.k;
            this.q = motionScene.l;
        }

        public Transition(MotionScene motionScene, Transition transition) {
            this.a = -1;
            this.b = false;
            this.c = -1;
            this.d = -1;
            this.e = 0;
            this.f = null;
            this.g = -1;
            this.h = 400;
            this.i = qf.HUE_RED;
            this.k = new ArrayList();
            this.l = null;
            this.m = new ArrayList();
            this.n = 0;
            this.o = false;
            this.p = -1;
            this.q = 0;
            this.r = 0;
            this.j = motionScene;
            this.h = motionScene.k;
            if (transition != null) {
                this.p = transition.p;
                this.e = transition.e;
                this.f = transition.f;
                this.g = transition.g;
                this.h = transition.h;
                this.k = transition.k;
                this.i = transition.i;
                this.q = transition.q;
            }
        }
    }

    public ConstraintSet getConstraintSet(int i) {
        return getConstraintSet(i, -1, -1);
    }

    public ConstraintSet getConstraintSet(Context context, String str) {
        int i = 0;
        while (true) {
            SparseArray sparseArray = this.h;
            if (i >= sparseArray.size()) {
                return null;
            }
            int iKeyAt = sparseArray.keyAt(i);
            if (str.equals(context.getResources().getResourceName(iKeyAt))) {
                return (ConstraintSet) sparseArray.get(iKeyAt);
            }
            i++;
        }
    }

    public void setTransition(Transition transition) {
        c cVar;
        this.c = transition;
        if (transition == null || (cVar = transition.l) == null) {
            return;
        }
        cVar.c(this.q);
    }

    public MotionScene(MotionLayout motionLayout) {
        this.b = null;
        this.c = null;
        this.d = false;
        this.e = new ArrayList();
        this.f = null;
        this.g = new ArrayList();
        this.h = new SparseArray();
        this.i = new HashMap();
        this.j = new SparseIntArray();
        this.k = 400;
        this.l = 0;
        this.n = false;
        this.o = false;
        this.a = motionLayout;
        this.r = new ViewTransitionController(motionLayout);
    }

    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
    }
}
