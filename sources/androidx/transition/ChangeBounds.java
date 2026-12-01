package androidx.transition;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.animation.TypeConverter;
import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.PointF;
import android.graphics.Rect;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import defpackage.a52;
import defpackage.ah2;
import defpackage.e72;
import defpackage.l7;
import defpackage.mg1;
import defpackage.ud2;
import defpackage.wk;
import defpackage.wm3;
import defpackage.xk;
import defpackage.yk;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ChangeBounds extends Transition {
    public static final wk R;
    public static final wk S;
    public static final wk T;
    public static final wk U;
    public static final wk V;
    public boolean P;
    public static final String[] Q = {"android:changeBounds:bounds", "android:changeBounds:clip", "android:changeBounds:parent", "android:changeBounds:windowX", "android:changeBounds:windowY"};
    public static final l7 W = new l7(3);

    static {
        Class<PointF> cls = PointF.class;
        String str = "topLeft";
        R = new wk(cls, str, (byte) 0);
        String str2 = "bottomRight";
        S = new wk(cls, str2, (byte) 1);
        T = new wk(cls, str2, (byte) 2);
        U = new wk(cls, str, (byte) 3);
        V = new wk(cls, "position", (byte) 4);
    }

    public ChangeBounds(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.P = false;
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.d);
        boolean z = e72.d((XmlResourceParser) attributeSet, "resizeClip") ? typedArrayObtainStyledAttributes.getBoolean(0, false) : false;
        typedArrayObtainStyledAttributes.recycle();
        setResizeClip(z);
    }

    @Override // androidx.transition.Transition
    public void captureEndValues(TransitionValues transitionValues) {
        q(transitionValues);
    }

    @Override // androidx.transition.Transition
    public void captureStartValues(TransitionValues transitionValues) {
        Rect rect;
        q(transitionValues);
        if (!this.P || (rect = (Rect) transitionValues.view.getTag(mg1.transition_clip)) == null) {
            return;
        }
        transitionValues.values.put("android:changeBounds:clip", rect);
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // androidx.transition.Transition
    public final Animator createAnimator(ViewGroup viewGroup, TransitionValues transitionValues, TransitionValues transitionValues2) {
        int i;
        int i2;
        Rect rect;
        ObjectAnimator objectAnimatorOfObject;
        Animator animatorOfObject;
        if (transitionValues == null || transitionValues2 == null) {
            return null;
        }
        Map<String, Object> map = transitionValues.values;
        Map<String, Object> map2 = transitionValues2.values;
        ViewGroup viewGroup2 = (ViewGroup) map.get("android:changeBounds:parent");
        ViewGroup viewGroup3 = (ViewGroup) map2.get("android:changeBounds:parent");
        if (viewGroup2 == null || viewGroup3 == null) {
            return null;
        }
        View view = transitionValues2.view;
        Rect rect2 = (Rect) transitionValues.values.get("android:changeBounds:bounds");
        Rect rect3 = (Rect) transitionValues2.values.get("android:changeBounds:bounds");
        int i3 = rect2.left;
        int i4 = rect3.left;
        int i5 = rect2.top;
        int i6 = rect3.top;
        int i7 = rect2.right;
        int i8 = rect3.right;
        int i9 = rect2.bottom;
        int i10 = rect3.bottom;
        int i11 = i7 - i3;
        int i12 = i9 - i5;
        int i13 = i8 - i4;
        int i14 = i10 - i6;
        Rect rect4 = (Rect) transitionValues.values.get("android:changeBounds:clip");
        Rect rect5 = (Rect) transitionValues2.values.get("android:changeBounds:clip");
        if ((i11 == 0 || i12 == 0) && (i13 == 0 || i14 == 0)) {
            i = 0;
        } else {
            i = (i3 == i4 && i5 == i6) ? 0 : 1;
            if (i7 != i8 || i9 != i10) {
                i++;
            }
        }
        if ((rect4 != null && !rect4.equals(rect5)) || (rect4 == null && rect5 != null)) {
            i++;
        }
        int i15 = i;
        if (i15 <= 0) {
            return null;
        }
        boolean z = this.P;
        wk wkVar = V;
        if (z) {
            ud2.a(view, i3, i5, i3 + Math.max(i11, i13), i5 + Math.max(i12, i14));
            ObjectAnimator objectAnimatorOfObject2 = (i3 == i4 && i5 == i6) ? null : ObjectAnimator.ofObject(view, wkVar, (TypeConverter) null, getPathMotion().getPath(i3, i5, i4, i6));
            boolean z2 = rect4 == null;
            if (z2) {
                i2 = 0;
                rect = new Rect(0, 0, i11, i12);
            } else {
                i2 = 0;
                rect = rect4;
            }
            int i16 = rect5 == null ? 1 : i2;
            Rect rect6 = i16 != 0 ? new Rect(i2, i2, i13, i14) : rect5;
            if (rect.equals(rect6)) {
                objectAnimatorOfObject = null;
            } else {
                view.setClipBounds(rect);
                Object[] objArr = new Object[2];
                objArr[i2] = rect;
                objArr[1] = rect6;
                objectAnimatorOfObject = ObjectAnimator.ofObject(view, "clipBounds", W, objArr);
                a aVar = new a(view, rect, z2, rect6, i16, i3, i5, i7, i9, i4, i6, i8, i10);
                objectAnimatorOfObject.addListener(aVar);
                addListener(aVar);
            }
            boolean z3 = a52.a;
            animatorOfObject = objectAnimatorOfObject2;
            if (objectAnimatorOfObject2 == null) {
                animatorOfObject = objectAnimatorOfObject;
            } else if (objectAnimatorOfObject != null) {
                AnimatorSet animatorSet = new AnimatorSet();
                animatorSet.playTogether(objectAnimatorOfObject2, objectAnimatorOfObject);
                animatorOfObject = animatorSet;
            }
        } else {
            ud2.a(view, i3, i5, i7, i9);
            if (i15 != 2) {
                animatorOfObject = (i3 == i4 && i5 == i6) ? ObjectAnimator.ofObject(view, T, (TypeConverter) null, getPathMotion().getPath(i7, i9, i8, i10)) : ObjectAnimator.ofObject(view, U, (TypeConverter) null, getPathMotion().getPath(i3, i5, i4, i6));
            } else if (i11 == i13 && i12 == i14) {
                animatorOfObject = ObjectAnimator.ofObject(view, wkVar, (TypeConverter) null, getPathMotion().getPath(i3, i5, i4, i6));
            } else {
                yk ykVar = new yk(view);
                ObjectAnimator objectAnimatorOfObject3 = ObjectAnimator.ofObject(ykVar, R, (TypeConverter) null, getPathMotion().getPath(i3, i5, i4, i6));
                ObjectAnimator objectAnimatorOfObject4 = ObjectAnimator.ofObject(ykVar, S, (TypeConverter) null, getPathMotion().getPath(i7, i9, i8, i10));
                AnimatorSet animatorSet2 = new AnimatorSet();
                animatorSet2.playTogether(objectAnimatorOfObject3, objectAnimatorOfObject4);
                animatorSet2.addListener(new xk(ykVar));
                animatorOfObject = animatorSet2;
            }
        }
        if (view.getParent() instanceof ViewGroup) {
            ViewGroup viewGroup4 = (ViewGroup) view.getParent();
            ah2.A(viewGroup4, true);
            getRootTransition().addListener(new b(viewGroup4));
        }
        return animatorOfObject;
    }

    public boolean getResizeClip() {
        return this.P;
    }

    @Override // androidx.transition.Transition
    public final String[] getTransitionProperties() {
        return Q;
    }

    @Override // androidx.transition.Transition
    public final boolean isSeekingSupported() {
        return true;
    }

    public final void q(TransitionValues transitionValues) {
        View view = transitionValues.view;
        if (!view.isLaidOut() && view.getWidth() == 0 && view.getHeight() == 0) {
            return;
        }
        transitionValues.values.put("android:changeBounds:bounds", new Rect(view.getLeft(), view.getTop(), view.getRight(), view.getBottom()));
        transitionValues.values.put("android:changeBounds:parent", transitionValues.view.getParent());
        if (this.P) {
            transitionValues.values.put("android:changeBounds:clip", view.getClipBounds());
        }
    }

    public void setResizeClip(boolean z) {
        this.P = z;
    }

    public ChangeBounds() {
        this.P = false;
    }
}
