package androidx.transition;

import android.animation.Animator;
import android.animation.ObjectAnimator;
import android.animation.PropertyValuesHolder;
import android.animation.TypeConverter;
import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Matrix;
import android.graphics.PointF;
import android.os.Build;
import android.util.AttributeSet;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.core.view.ViewCompat;
import defpackage.ag0;
import defpackage.ah2;
import defpackage.al;
import defpackage.bg0;
import defpackage.bl;
import defpackage.cg0;
import defpackage.cl;
import defpackage.e72;
import defpackage.jj1;
import defpackage.l7;
import defpackage.mg1;
import defpackage.my1;
import defpackage.qf;
import defpackage.ua;
import defpackage.ud2;
import defpackage.vx0;
import defpackage.wk;
import defpackage.wm3;
import defpackage.zf0;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.util.ArrayList;
import org.xmlpull.v1.XmlPullParser;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ChangeTransform extends Transition {
    public static final String[] S = {"android:changeTransform:matrix", "android:changeTransform:transforms", "android:changeTransform:parentMatrix"};
    public static final wk T = new wk(float[].class, "nonTranslations", (byte) 6);
    public static final wk U = new wk(PointF.class, "translations", (byte) 7);
    public static final boolean V = true;
    public boolean P;
    public boolean Q;
    public final Matrix R;

    public ChangeTransform(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.P = true;
        this.Q = true;
        this.R = new Matrix();
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.g);
        XmlPullParser xmlPullParser = (XmlPullParser) attributeSet;
        this.P = !e72.d(xmlPullParser, "reparentWithOverlay") ? true : typedArrayObtainStyledAttributes.getBoolean(1, true);
        this.Q = e72.d(xmlPullParser, "reparent") ? typedArrayObtainStyledAttributes.getBoolean(0, true) : true;
        typedArrayObtainStyledAttributes.recycle();
    }

    @Override // androidx.transition.Transition
    public void captureEndValues(TransitionValues transitionValues) {
        q(transitionValues);
    }

    @Override // androidx.transition.Transition
    public void captureStartValues(TransitionValues transitionValues) {
        q(transitionValues);
        if (V) {
            return;
        }
        ((ViewGroup) transitionValues.view.getParent()).startViewTransition(transitionValues.view);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Unreachable blocks removed: 1, instructions: 1 */
    @Override // androidx.transition.Transition
    public final Animator createAnimator(ViewGroup viewGroup, TransitionValues transitionValues, TransitionValues transitionValues2) {
        int i;
        char c;
        ObjectAnimator objectAnimatorOfPropertyValuesHolder;
        int i2;
        Object obj;
        ObjectAnimator objectAnimator;
        int i3;
        boolean z;
        ag0 ag0Var;
        ArrayList arrayList;
        ArrayList arrayList2;
        ObjectAnimator objectAnimator2;
        int i4;
        boolean z2;
        int i5;
        int iIntValue;
        ag0 ag0Var2;
        zf0 zf0Var;
        bg0 bg0Var;
        TransitionValues transitionValuesH;
        if (transitionValues == null || transitionValues2 == null || !transitionValues.values.containsKey("android:changeTransform:parent") || !transitionValues2.values.containsKey("android:changeTransform:parent")) {
            return null;
        }
        ViewGroup viewGroup2 = (ViewGroup) transitionValues.values.get("android:changeTransform:parent");
        ViewGroup viewGroup3 = (ViewGroup) transitionValues2.values.get("android:changeTransform:parent");
        boolean z3 = this.Q && (!(k(viewGroup2) && k(viewGroup3)) ? viewGroup2 == viewGroup3 : !((transitionValuesH = h(viewGroup2, true)) == null || viewGroup3 != transitionValuesH.view));
        Matrix matrix = (Matrix) transitionValues.values.get("android:changeTransform:intermediateMatrix");
        if (matrix != null) {
            transitionValues.values.put("android:changeTransform:matrix", matrix);
        }
        Matrix matrix2 = (Matrix) transitionValues.values.get("android:changeTransform:intermediateParentMatrix");
        if (matrix2 != null) {
            transitionValues.values.put("android:changeTransform:parentMatrix", matrix2);
        }
        if (z3) {
            Matrix matrix3 = (Matrix) transitionValues2.values.get("android:changeTransform:parentMatrix");
            transitionValues2.view.setTag(mg1.parent_matrix, matrix3);
            Matrix matrix4 = this.R;
            matrix4.reset();
            matrix3.invert(matrix4);
            Matrix matrix5 = (Matrix) transitionValues.values.get("android:changeTransform:matrix");
            if (matrix5 == null) {
                matrix5 = new Matrix();
                transitionValues.values.put("android:changeTransform:matrix", matrix5);
            }
            matrix5.postConcat((Matrix) transitionValues.values.get("android:changeTransform:parentMatrix"));
            matrix5.postConcat(matrix4);
        }
        Matrix matrix6 = (Matrix) transitionValues.values.get("android:changeTransform:matrix");
        Matrix matrix7 = (Matrix) transitionValues2.values.get("android:changeTransform:matrix");
        if (matrix6 == null) {
            matrix6 = vx0.a;
        }
        if (matrix7 == null) {
            matrix7 = vx0.a;
        }
        Matrix matrix8 = matrix7;
        if (matrix6.equals(matrix8)) {
            c = 1;
            obj = "android:changeTransform:parentMatrix";
            objectAnimatorOfPropertyValuesHolder = null;
            i2 = 2;
            i = 0;
        } else {
            i = 0;
            cl clVar = (cl) transitionValues2.values.get("android:changeTransform:transforms");
            View view = transitionValues2.view;
            view.setTranslationX(qf.HUE_RED);
            view.setTranslationY(qf.HUE_RED);
            ViewCompat.setTranslationZ(view, qf.HUE_RED);
            view.setScaleX(1.0f);
            view.setScaleY(1.0f);
            view.setRotationX(qf.HUE_RED);
            view.setRotationY(qf.HUE_RED);
            view.setRotation(qf.HUE_RED);
            float[] fArr = new float[9];
            matrix6.getValues(fArr);
            float[] fArr2 = new float[9];
            matrix8.getValues(fArr2);
            bl blVar = new bl(view, fArr);
            l7 l7Var = new l7((byte) 1);
            l7Var.b = new float[9];
            c = 1;
            objectAnimatorOfPropertyValuesHolder = ObjectAnimator.ofPropertyValuesHolder(blVar, PropertyValuesHolder.ofObject(T, l7Var, fArr, fArr2), PropertyValuesHolder.ofObject(U, (TypeConverter) null, getPathMotion().getPath(fArr[2], fArr[5], fArr2[2], fArr2[5])));
            i2 = 2;
            obj = "android:changeTransform:parentMatrix";
            al alVar = new al(view, clVar, blVar, matrix8, z3, this.P);
            objectAnimatorOfPropertyValuesHolder.addListener(alVar);
            objectAnimatorOfPropertyValuesHolder.addPauseListener(alVar);
        }
        boolean z4 = V;
        if (z3 && objectAnimatorOfPropertyValuesHolder != null && this.P) {
            View view2 = transitionValues2.view;
            Matrix matrix9 = new Matrix((Matrix) transitionValues2.values.get(obj));
            ud2.a.u(viewGroup, matrix9);
            if (Build.VERSION.SDK_INT == 28) {
                if (!bg0.e) {
                    try {
                        bg0.b();
                        Class cls = bg0.b;
                        Class<?>[] clsArr = new Class[3];
                        clsArr[i] = View.class;
                        clsArr[c] = ViewGroup.class;
                        clsArr[i2] = Matrix.class;
                        Method declaredMethod = cls.getDeclaredMethod("addGhost", clsArr);
                        bg0.d = declaredMethod;
                        declaredMethod.setAccessible(c);
                    } catch (NoSuchMethodException e) {
                        Log.i("GhostViewApi21", "Failed to retrieve addGhost method", e);
                    }
                    c = 1;
                    bg0.e = true;
                }
                Method method = bg0.d;
                if (method != null) {
                    try {
                        Object[] objArr = new Object[3];
                        objArr[i] = view2;
                        objArr[c] = viewGroup;
                        objArr[i2] = matrix9;
                        bg0Var = new bg0((View) method.invoke(null, objArr));
                    } catch (IllegalAccessException unused) {
                        bg0Var = null;
                    } catch (InvocationTargetException e2) {
                        my1.m(e2.getCause());
                        return null;
                    }
                } else {
                    bg0Var = null;
                }
                objectAnimator = objectAnimatorOfPropertyValuesHolder;
                z = z4;
                zf0Var = bg0Var;
            } else {
                int i6 = cg0.g;
                if (!(view2.getParent() instanceof ViewGroup)) {
                    jj1.h("Ghosted views must be parented by a ViewGroup");
                    return null;
                }
                int i7 = ag0.c;
                int i8 = mg1.ghost_view_holder;
                ag0 ag0Var3 = (ag0) viewGroup.getTag(i8);
                cg0 cg0Var = (cg0) view2.getTag(mg1.ghost_view);
                if (cg0Var == null || (ag0Var2 = (ag0) cg0Var.getParent()) == ag0Var3) {
                    i3 = i;
                } else {
                    i3 = cg0Var.d;
                    ag0Var2.removeView(cg0Var);
                    cg0Var = null;
                }
                if (cg0Var == null) {
                    cg0Var = new cg0(view2);
                    cg0Var.setMatrix(matrix9);
                    if (ag0Var3 == null) {
                        ag0 ag0Var4 = new ag0(viewGroup.getContext());
                        ag0Var4.setClipChildren(i);
                        ag0Var4.a = viewGroup;
                        viewGroup.setTag(i8, ag0Var4);
                        ViewCompat.addOverlayView(viewGroup, ag0Var4);
                        ag0Var4.b = true;
                        ag0Var = ag0Var4;
                    } else {
                        ViewGroup viewGroup4 = ag0Var3.a;
                        if (!ag0Var3.b) {
                            my1.k("This GhostViewHolder is detached!");
                            return null;
                        }
                        viewGroup4.getOverlay().remove(ag0Var3);
                        viewGroup4.getOverlay().add(ag0Var3);
                        ag0Var = ag0Var3;
                    }
                    int i9 = i2;
                    ud2.a(ag0Var, ag0Var.getLeft(), ag0Var.getTop(), viewGroup.getWidth() + ag0Var.getLeft(), viewGroup.getHeight() + ag0Var.getTop());
                    ud2.a(cg0Var, cg0Var.getLeft(), cg0Var.getTop(), viewGroup.getWidth() + cg0Var.getLeft(), viewGroup.getHeight() + cg0Var.getTop());
                    ArrayList arrayList3 = new ArrayList();
                    ag0.a(cg0Var.c, arrayList3);
                    ArrayList arrayList4 = new ArrayList();
                    int childCount = ag0Var.getChildCount() - 1;
                    int i10 = 0;
                    while (i10 <= childCount) {
                        int i11 = (i10 + childCount) / 2;
                        ag0.a(((cg0) ag0Var.getChildAt(i11)).c, arrayList4);
                        if (arrayList3.isEmpty() || arrayList4.isEmpty()) {
                            arrayList = arrayList3;
                            arrayList2 = arrayList4;
                            objectAnimator2 = objectAnimatorOfPropertyValuesHolder;
                            i4 = childCount;
                        } else {
                            objectAnimator2 = objectAnimatorOfPropertyValuesHolder;
                            i4 = childCount;
                            if (arrayList3.get(0) != arrayList4.get(0)) {
                                arrayList = arrayList3;
                            } else {
                                int iMin = Math.min(arrayList3.size(), arrayList4.size());
                                int i12 = 1;
                                while (true) {
                                    if (i12 < iMin) {
                                        View view3 = (View) arrayList3.get(i12);
                                        arrayList = arrayList3;
                                        View view4 = (View) arrayList4.get(i12);
                                        if (view3 != view4) {
                                            ViewGroup viewGroup5 = (ViewGroup) view3.getParent();
                                            int childCount2 = viewGroup5.getChildCount();
                                            if (view3.getZ() == view4.getZ()) {
                                                arrayList2 = arrayList4;
                                                int i13 = 0;
                                                while (true) {
                                                    if (i13 < childCount2) {
                                                        int i14 = childCount2;
                                                        z2 = z4;
                                                        if (Build.VERSION.SDK_INT >= 29) {
                                                            iIntValue = ua.h(viewGroup5, i13);
                                                            i13 = i13;
                                                            i5 = i9;
                                                        } else {
                                                            if (!ah2.f) {
                                                                try {
                                                                    Class[] clsArr2 = new Class[i9];
                                                                    Class cls2 = Integer.TYPE;
                                                                    clsArr2[0] = cls2;
                                                                    clsArr2[1] = cls2;
                                                                    Method declaredMethod2 = ViewGroup.class.getDeclaredMethod("getChildDrawingOrder", clsArr2);
                                                                    ah2.e = declaredMethod2;
                                                                    declaredMethod2.setAccessible(true);
                                                                } catch (NoSuchMethodException unused2) {
                                                                }
                                                                ah2.f = true;
                                                            }
                                                            Method method2 = ah2.e;
                                                            if (method2 != null) {
                                                                i5 = 2;
                                                                try {
                                                                    Object[] objArr2 = new Object[2];
                                                                    try {
                                                                        objArr2[0] = Integer.valueOf(viewGroup5.getChildCount());
                                                                        objArr2[1] = Integer.valueOf(i13);
                                                                        iIntValue = ((Integer) method2.invoke(viewGroup5, objArr2)).intValue();
                                                                    } catch (IllegalAccessException | InvocationTargetException unused3) {
                                                                        iIntValue = i13;
                                                                    }
                                                                } catch (IllegalAccessException | InvocationTargetException unused4) {
                                                                }
                                                            } else {
                                                                i5 = 2;
                                                            }
                                                            iIntValue = i13;
                                                        }
                                                        View childAt = viewGroup5.getChildAt(iIntValue);
                                                        if (childAt != view3) {
                                                            if (childAt != view4) {
                                                                i13++;
                                                                i9 = i5;
                                                                childCount2 = i14;
                                                                z4 = z2;
                                                            }
                                                        }
                                                    }
                                                    i10 = i11 + 1;
                                                    childCount = i4;
                                                }
                                            } else if (view3.getZ() <= view4.getZ()) {
                                                arrayList2 = arrayList4;
                                                z2 = z4;
                                                i5 = i9;
                                            }
                                            childCount = i11 - 1;
                                        } else {
                                            i12++;
                                            arrayList3 = arrayList;
                                            z4 = z4;
                                        }
                                    } else {
                                        arrayList = arrayList3;
                                        arrayList2 = arrayList4;
                                        z2 = z4;
                                        i5 = i9;
                                        if (arrayList2.size() == iMin) {
                                            i10 = i11 + 1;
                                            childCount = i4;
                                        } else {
                                            childCount = i11 - 1;
                                        }
                                    }
                                    arrayList2.clear();
                                    arrayList3 = arrayList;
                                    i9 = i5;
                                    objectAnimatorOfPropertyValuesHolder = objectAnimator2;
                                    arrayList4 = arrayList2;
                                    z4 = z2;
                                }
                            }
                            arrayList2 = arrayList4;
                        }
                        z2 = z4;
                        i5 = i9;
                        i10 = i11 + 1;
                        childCount = i4;
                        arrayList2.clear();
                        arrayList3 = arrayList;
                        i9 = i5;
                        objectAnimatorOfPropertyValuesHolder = objectAnimator2;
                        arrayList4 = arrayList2;
                        z4 = z2;
                    }
                    objectAnimator = objectAnimatorOfPropertyValuesHolder;
                    z = z4;
                    if (i10 < 0 || i10 >= ag0Var.getChildCount()) {
                        ag0Var.addView(cg0Var);
                    } else {
                        ag0Var.addView(cg0Var, i10);
                    }
                    cg0Var.d = i3;
                } else {
                    objectAnimator = objectAnimatorOfPropertyValuesHolder;
                    z = z4;
                    cg0Var.setMatrix(matrix9);
                }
                cg0 cg0Var2 = cg0Var;
                cg0Var2.d++;
                zf0Var = cg0Var2;
            }
            if (zf0Var != null) {
                zf0Var.a(transitionValues.view, (ViewGroup) transitionValues.values.get("android:changeTransform:parent"));
                Transition transition = this;
                while (true) {
                    TransitionSet transitionSet = transition.r;
                    if (transitionSet == null) {
                        break;
                    }
                    transition = transitionSet;
                }
                e eVar = new e();
                eVar.a = view2;
                eVar.b = zf0Var;
                transition.addListener(eVar);
                if (z) {
                    View view5 = transitionValues.view;
                    if (view5 != transitionValues2.view) {
                        ud2.b(view5, qf.HUE_RED);
                    }
                    ud2.b(view2, 1.0f);
                }
            }
        } else {
            objectAnimator = objectAnimatorOfPropertyValuesHolder;
            if (!z4) {
                viewGroup2.endViewTransition(transitionValues.view);
            }
        }
        return objectAnimator;
    }

    public boolean getReparent() {
        return this.Q;
    }

    public boolean getReparentWithOverlay() {
        return this.P;
    }

    @Override // androidx.transition.Transition
    public final String[] getTransitionProperties() {
        return S;
    }

    public final void q(TransitionValues transitionValues) {
        View view = transitionValues.view;
        if (view.getVisibility() == 8) {
            return;
        }
        transitionValues.values.put("android:changeTransform:parent", view.getParent());
        transitionValues.values.put("android:changeTransform:transforms", new cl(view));
        Matrix matrix = view.getMatrix();
        transitionValues.values.put("android:changeTransform:matrix", (matrix == null || matrix.isIdentity()) ? null : new Matrix(matrix));
        if (this.Q) {
            Matrix matrix2 = new Matrix();
            ViewGroup viewGroup = (ViewGroup) view.getParent();
            ud2.a.t(viewGroup, matrix2);
            matrix2.preTranslate(-viewGroup.getScrollX(), -viewGroup.getScrollY());
            transitionValues.values.put("android:changeTransform:parentMatrix", matrix2);
            transitionValues.values.put("android:changeTransform:intermediateMatrix", view.getTag(mg1.transition_transform));
            transitionValues.values.put("android:changeTransform:intermediateParentMatrix", view.getTag(mg1.parent_matrix));
        }
    }

    public void setReparent(boolean z) {
        this.Q = z;
    }

    public void setReparentWithOverlay(boolean z) {
        this.P = z;
    }

    public ChangeTransform() {
        this.P = true;
        this.Q = true;
        this.R = new Matrix();
    }
}
