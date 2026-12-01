package androidx.transition;

import android.animation.Animator;
import android.animation.ObjectAnimator;
import android.content.Context;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import defpackage.e72;
import defpackage.mg1;
import defpackage.qf;
import defpackage.ud2;
import defpackage.wm3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Fade extends Visibility {
    public static final int IN = 1;
    public static final int OUT = 2;

    public Fade(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, wm3.f);
        setMode(e72.b(typedArrayObtainStyledAttributes, (XmlResourceParser) attributeSet, "fadingMode", 0, getMode()));
        typedArrayObtainStyledAttributes.recycle();
    }

    public static float t(TransitionValues transitionValues, float f) {
        Float f2;
        return (transitionValues == null || (f2 = (Float) transitionValues.values.get("android:fade:transitionAlpha")) == null) ? f : f2.floatValue();
    }

    @Override // androidx.transition.Visibility, androidx.transition.Transition
    public final void captureStartValues(TransitionValues transitionValues) {
        super.captureStartValues(transitionValues);
        Float fValueOf = (Float) transitionValues.view.getTag(mg1.transition_pause_alpha);
        if (fValueOf == null) {
            if (transitionValues.view.getVisibility() == 0) {
                fValueOf = Float.valueOf(ud2.a.d(transitionValues.view));
            } else {
                fValueOf = Float.valueOf(qf.HUE_RED);
            }
        }
        transitionValues.values.put("android:fade:transitionAlpha", fValueOf);
    }

    @Override // androidx.transition.Transition
    public final boolean isSeekingSupported() {
        return true;
    }

    @Override // androidx.transition.Visibility
    public final Animator onAppear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        ud2.a.getClass();
        return s(view, t(transitionValues, qf.HUE_RED), 1.0f);
    }

    @Override // androidx.transition.Visibility
    public final Animator onDisappear(ViewGroup viewGroup, View view, TransitionValues transitionValues, TransitionValues transitionValues2) {
        ud2.a.getClass();
        ObjectAnimator objectAnimatorS = s(view, t(transitionValues, 1.0f), qf.HUE_RED);
        if (objectAnimatorS == null) {
            ud2.b(view, t(transitionValues2, 1.0f));
        }
        return objectAnimatorS;
    }

    public final ObjectAnimator s(View view, float f, float f2) {
        if (f == f2) {
            return null;
        }
        ud2.b(view, f);
        ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(view, ud2.b, f2);
        f fVar = new f(view);
        objectAnimatorOfFloat.addListener(fVar);
        getRootTransition().addListener(fVar);
        return objectAnimatorOfFloat;
    }

    public Fade() {
    }

    public Fade(int i) {
        setMode(i);
    }
}
