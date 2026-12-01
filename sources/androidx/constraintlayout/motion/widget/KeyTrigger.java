package androidx.constraintlayout.motion.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.RectF;
import android.util.AttributeSet;
import android.util.Log;
import android.util.SparseIntArray;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.constraintlayout.motion.utils.ViewSpline;
import androidx.constraintlayout.widget.ConstraintAttribute;
import defpackage.gi1;
import defpackage.hq0;
import defpackage.qf;
import java.lang.reflect.Method;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyTrigger extends Key {
    public static final String CROSS = "CROSS";
    public static final int KEY_TYPE = 5;
    public static final String NEGATIVE_CROSS = "negativeCross";
    public static final String POSITIVE_CROSS = "positiveCross";
    public static final String POST_LAYOUT = "postLayout";
    public static final String TRIGGER_COLLISION_ID = "triggerCollisionId";
    public static final String TRIGGER_COLLISION_VIEW = "triggerCollisionView";
    public static final String TRIGGER_ID = "triggerID";
    public static final String TRIGGER_RECEIVER = "triggerReceiver";
    public static final String TRIGGER_SLACK = "triggerSlack";
    public static final String VIEW_TRANSITION_ON_CROSS = "viewTransitionOnCross";
    public static final String VIEW_TRANSITION_ON_NEGATIVE_CROSS = "viewTransitionOnNegativeCross";
    public static final String VIEW_TRANSITION_ON_POSITIVE_CROSS = "viewTransitionOnPositiveCross";
    public float e = 0.1f;
    public int f;
    public int g;
    public int h;
    public RectF i;
    public RectF j;
    public HashMap k;
    public String l;
    public int m;
    public String n;
    public String o;
    public int p;
    public int q;
    public View r;
    public boolean s;
    public boolean t;
    public boolean u;
    public float v;
    public float w;
    public boolean x;

    public KeyTrigger() {
        int i = Key.UNSET;
        this.f = i;
        this.g = i;
        this.h = i;
        this.i = new RectF();
        this.j = new RectF();
        this.k = new HashMap();
        this.l = null;
        int i2 = Key.UNSET;
        this.m = i2;
        this.n = null;
        this.o = null;
        this.p = i2;
        this.q = i2;
        this.r = null;
        this.s = true;
        this.t = true;
        this.u = true;
        this.v = Float.NaN;
        this.x = false;
        this.mType = 5;
        this.d = new HashMap();
    }

    public static void d(RectF rectF, View view, boolean z) {
        rectF.top = view.getTop();
        rectF.bottom = view.getBottom();
        rectF.left = view.getLeft();
        rectF.right = view.getRight();
        if (z) {
            view.getMatrix().mapRect(rectF);
        }
    }

    public final void c(View view, String str) {
        Method method;
        if (str == null) {
            return;
        }
        if (str.startsWith(".")) {
            boolean z = str.length() == 1;
            if (!z) {
                str = str.substring(1).toLowerCase(Locale.ROOT);
            }
            for (String str2 : this.d.keySet()) {
                String lowerCase = str2.toLowerCase(Locale.ROOT);
                if (z || lowerCase.matches(str)) {
                    ConstraintAttribute constraintAttribute = (ConstraintAttribute) this.d.get(str2);
                    if (constraintAttribute != null) {
                        constraintAttribute.applyCustom(view);
                    }
                }
            }
            return;
        }
        if (this.k.containsKey(str)) {
            method = (Method) this.k.get(str);
            if (method == null) {
                return;
            }
        } else {
            method = null;
        }
        if (method == null) {
            try {
                method = view.getClass().getMethod(str, null);
                this.k.put(str, method);
            } catch (NoSuchMethodException unused) {
                this.k.put(str, null);
                Log.e(TypedValues.TriggerType.NAME, "Could not find method \"" + str + "\"on class " + view.getClass().getSimpleName() + " " + Debug.getName(view));
                return;
            }
        }
        try {
            method.invoke(view, null);
        } catch (Exception unused2) {
            Log.e(TypedValues.TriggerType.NAME, "Exception in call \"" + this.l + "\"on class " + view.getClass().getSimpleName() + " " + Debug.getName(view));
        }
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    /* JADX INFO: renamed from: clone */
    public Key mo3clone() {
        KeyTrigger keyTrigger = new KeyTrigger();
        keyTrigger.copy(this);
        return keyTrigger;
    }

    /* JADX WARN: Code duplicated, block: B:36:0x0088  */
    /* JADX WARN: Code duplicated, block: B:41:0x009a  */
    /* JADX WARN: Code duplicated, block: B:43:0x00a6  */
    /* JADX WARN: Code duplicated, block: B:47:0x00af  */
    /* JADX WARN: Code duplicated, block: B:49:0x00b9  */
    /* JADX WARN: Code duplicated, block: B:52:0x00c1  */
    /* JADX WARN: Code duplicated, block: B:54:0x00cd  */
    public void conditionallyFire(float f, View view) {
        boolean z;
        boolean z2;
        float f2;
        boolean z3;
        boolean z4;
        float f3;
        float f4;
        boolean z5;
        float f5;
        boolean z6;
        if (this.q != Key.UNSET) {
            View viewFindViewById = this.r;
            if (viewFindViewById == null) {
                viewFindViewById = ((ViewGroup) view.getParent()).findViewById(this.q);
                this.r = viewFindViewById;
            }
            d(this.i, viewFindViewById, this.x);
            d(this.j, view, this.x);
            boolean zIntersect = this.i.intersect(this.j);
            boolean z7 = this.s;
            if (zIntersect) {
                if (z7) {
                    this.s = false;
                    z = true;
                } else {
                    z = false;
                }
                if (this.u) {
                    this.u = false;
                    z6 = true;
                } else {
                    z6 = false;
                }
                this.t = true;
                z5 = z6;
                z3 = false;
            } else {
                if (z7) {
                    z = false;
                } else {
                    this.s = true;
                    z = true;
                }
                if (this.t) {
                    this.t = false;
                    z3 = true;
                } else {
                    z3 = false;
                }
                this.u = true;
                z5 = false;
            }
        } else {
            boolean z8 = this.s;
            float f6 = this.v;
            if (z8) {
                if ((this.w - f6) * (f - f6) < qf.HUE_RED) {
                    this.s = false;
                    z = true;
                }
                z2 = this.t;
                f2 = this.v;
                if (z2) {
                    f5 = f - f2;
                    if ((this.w - f2) * f5 >= qf.HUE_RED && f5 < qf.HUE_RED) {
                        this.t = false;
                        z3 = true;
                    }
                    z4 = this.u;
                    f3 = this.v;
                    if (z4) {
                        f4 = f - f3;
                        if ((this.w - f3) * f4 >= qf.HUE_RED && f4 > qf.HUE_RED) {
                            this.u = false;
                            z5 = true;
                        }
                    } else if (Math.abs(f - f3) > this.e) {
                        this.u = true;
                    }
                    z5 = false;
                } else if (Math.abs(f - f2) > this.e) {
                    this.t = true;
                }
                z3 = false;
                z4 = this.u;
                f3 = this.v;
                if (z4) {
                    f4 = f - f3;
                    if ((this.w - f3) * f4 >= qf.HUE_RED) {
                    }
                } else if (Math.abs(f - f3) > this.e) {
                    this.u = true;
                }
                z5 = false;
            } else if (Math.abs(f - f6) > this.e) {
                this.s = true;
            }
            z = false;
            z2 = this.t;
            f2 = this.v;
            if (z2) {
                f5 = f - f2;
                if ((this.w - f2) * f5 >= qf.HUE_RED) {
                }
                z4 = this.u;
                f3 = this.v;
                if (z4) {
                    f4 = f - f3;
                    if ((this.w - f3) * f4 >= qf.HUE_RED) {
                    }
                } else if (Math.abs(f - f3) > this.e) {
                    this.u = true;
                }
                z5 = false;
            } else if (Math.abs(f - f2) > this.e) {
                this.t = true;
            }
            z3 = false;
            z4 = this.u;
            f3 = this.v;
            if (z4) {
                f4 = f - f3;
                if ((this.w - f3) * f4 >= qf.HUE_RED) {
                }
            } else if (Math.abs(f - f3) > this.e) {
                this.u = true;
            }
            z5 = false;
        }
        this.w = f;
        if (z3 || z || z5) {
            ((MotionLayout) view.getParent()).fireTrigger(this.p, z5, f);
        }
        View viewFindViewById2 = this.m == Key.UNSET ? view : ((MotionLayout) view.getParent()).findViewById(this.m);
        if (z3) {
            String str = this.n;
            if (str != null) {
                c(viewFindViewById2, str);
            }
            if (this.f != Key.UNSET) {
                ((MotionLayout) view.getParent()).viewTransition(this.f, viewFindViewById2);
            }
        }
        if (z5) {
            String str2 = this.o;
            if (str2 != null) {
                c(viewFindViewById2, str2);
            }
            if (this.g != Key.UNSET) {
                ((MotionLayout) view.getParent()).viewTransition(this.g, viewFindViewById2);
            }
        }
        if (z) {
            String str3 = this.l;
            if (str3 != null) {
                c(viewFindViewById2, str3);
            }
            if (this.h != Key.UNSET) {
                ((MotionLayout) view.getParent()).viewTransition(this.h, viewFindViewById2);
            }
        }
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public final Key copy(Key key) {
        super.copy(key);
        KeyTrigger keyTrigger = (KeyTrigger) key;
        keyTrigger.getClass();
        this.l = keyTrigger.l;
        this.m = keyTrigger.m;
        this.n = keyTrigger.n;
        this.o = keyTrigger.o;
        this.p = keyTrigger.p;
        this.q = keyTrigger.q;
        this.r = keyTrigger.r;
        this.e = keyTrigger.e;
        this.s = keyTrigger.s;
        this.t = keyTrigger.t;
        this.u = keyTrigger.u;
        this.v = keyTrigger.v;
        this.w = keyTrigger.w;
        this.x = keyTrigger.x;
        this.i = keyTrigger.i;
        this.j = keyTrigger.j;
        this.k = keyTrigger.k;
        return this;
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void load(Context context, AttributeSet attributeSet) {
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.KeyTrigger);
        SparseIntArray sparseIntArray = hq0.a;
        int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
        for (int i = 0; i < indexCount; i++) {
            int index = typedArrayObtainStyledAttributes.getIndex(i);
            SparseIntArray sparseIntArray2 = hq0.a;
            switch (sparseIntArray2.get(index)) {
                case 1:
                    this.n = typedArrayObtainStyledAttributes.getString(index);
                    break;
                case 2:
                    this.o = typedArrayObtainStyledAttributes.getString(index);
                    break;
                case 3:
                default:
                    Log.e(TypedValues.TriggerType.NAME, "unused attribute 0x" + Integer.toHexString(index) + "   " + sparseIntArray2.get(index));
                    break;
                case 4:
                    this.l = typedArrayObtainStyledAttributes.getString(index);
                    break;
                case 5:
                    this.e = typedArrayObtainStyledAttributes.getFloat(index, this.e);
                    break;
                case 6:
                    this.p = typedArrayObtainStyledAttributes.getResourceId(index, this.p);
                    break;
                case 7:
                    if (MotionLayout.IS_IN_EDIT_MODE) {
                        int resourceId = typedArrayObtainStyledAttributes.getResourceId(index, this.b);
                        this.b = resourceId;
                        if (resourceId == -1) {
                            this.c = typedArrayObtainStyledAttributes.getString(index);
                        }
                    } else if (typedArrayObtainStyledAttributes.peekValue(index).type == 3) {
                        this.c = typedArrayObtainStyledAttributes.getString(index);
                    } else {
                        this.b = typedArrayObtainStyledAttributes.getResourceId(index, this.b);
                    }
                    break;
                case 8:
                    int integer = typedArrayObtainStyledAttributes.getInteger(index, this.a);
                    this.a = integer;
                    this.v = (integer + 0.5f) / 100.0f;
                    break;
                case 9:
                    this.q = typedArrayObtainStyledAttributes.getResourceId(index, this.q);
                    break;
                case 10:
                    this.x = typedArrayObtainStyledAttributes.getBoolean(index, this.x);
                    break;
                case 11:
                    this.m = typedArrayObtainStyledAttributes.getResourceId(index, this.m);
                    break;
                case 12:
                    this.h = typedArrayObtainStyledAttributes.getResourceId(index, this.h);
                    break;
                case 13:
                    this.f = typedArrayObtainStyledAttributes.getResourceId(index, this.f);
                    break;
                case 14:
                    this.g = typedArrayObtainStyledAttributes.getResourceId(index, this.g);
                    break;
            }
        }
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void setValue(String str, Object obj) {
        str.getClass();
        switch (str) {
            case "positiveCross":
                this.o = obj.toString();
                break;
            case "viewTransitionOnPositiveCross":
                this.g = Key.b(obj);
                break;
            case "triggerCollisionId":
                this.q = Key.b(obj);
                break;
            case "triggerID":
                this.p = Key.b(obj);
                break;
            case "negativeCross":
                this.n = obj.toString();
                break;
            case "triggerCollisionView":
                this.r = (View) obj;
                break;
            case "viewTransitionOnNegativeCross":
                this.f = Key.b(obj);
                break;
            case "CROSS":
                this.l = obj.toString();
                break;
            case "triggerSlack":
                this.e = Key.a(obj);
                break;
            case "viewTransitionOnCross":
                this.h = Key.b(obj);
                break;
            case "postLayout":
                this.x = obj instanceof Boolean ? ((Boolean) obj).booleanValue() : Boolean.parseBoolean(obj.toString());
                break;
            case "triggerReceiver":
                this.m = Key.b(obj);
                break;
        }
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void addValues(HashMap<String, ViewSpline> map) {
    }

    @Override // androidx.constraintlayout.motion.widget.Key
    public void getAttributeNames(HashSet<String> hashSet) {
    }
}
