package com.google.android.material.transformation;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.content.Context;
import android.content.res.ColorStateList;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.util.Pair;
import android.util.Property;
import android.view.View;
import android.view.ViewAnimationUtils;
import android.view.ViewGroup;
import android.widget.ImageView;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import androidx.coordinatorlayout.widget.CoordinatorLayout;
import androidx.core.view.ViewCompat;
import com.google.android.material.floatingactionbutton.FloatingActionButton;
import defpackage.bn;
import defpackage.c10;
import defpackage.cm;
import defpackage.dn;
import defpackage.e03;
import defpackage.gn;
import defpackage.hn;
import defpackage.ic1;
import defpackage.in;
import defpackage.j42;
import defpackage.k42;
import defpackage.k7;
import defpackage.m7;
import defpackage.my1;
import defpackage.n00;
import defpackage.n80;
import defpackage.o80;
import defpackage.p11;
import defpackage.pg1;
import defpackage.qf;
import defpackage.qv1;
import defpackage.tx0;
import defpackage.xa;
import defpackage.xe;
import defpackage.y11;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public abstract class FabTransformationBehavior extends ExpandableTransformationBehavior {
    public final Rect c;
    public final RectF d;
    public final RectF e;
    public final int[] f;
    public float g;
    public float h;

    public FabTransformationBehavior() {
        this.c = new Rect();
        this.d = new RectF();
        this.e = new RectF();
        this.f = new int[2];
    }

    public static Pair c(float f, float f2, boolean z, o80 o80Var) {
        y11 y11VarF;
        y11 y11VarF2;
        if (f == qf.HUE_RED || f2 == qf.HUE_RED) {
            y11VarF = o80Var.timings.f("translationXLinear");
            y11VarF2 = o80Var.timings.f("translationYLinear");
        } else if ((!z || f2 >= qf.HUE_RED) && (z || f2 <= qf.HUE_RED)) {
            y11VarF = o80Var.timings.f("translationXCurveDownwards");
            y11VarF2 = o80Var.timings.f("translationYCurveDownwards");
        } else {
            y11VarF = o80Var.timings.f("translationXCurveUpwards");
            y11VarF2 = o80Var.timings.f("translationYCurveUpwards");
        }
        return new Pair(y11VarF, y11VarF2);
    }

    public static float f(o80 o80Var, y11 y11Var, float f) {
        long j = y11Var.a;
        long j2 = y11Var.b;
        y11 y11VarF = o80Var.timings.f("expansion");
        return k7.a(f, qf.HUE_RED, y11Var.b().getInterpolation((((y11VarF.a + y11VarF.b) + 17) - j) / j2));
    }

    /* JADX WARN: Code duplicated, block: B:104:0x0359  */
    /* JADX WARN: Code duplicated, block: B:31:0x0146  */
    /* JADX WARN: Multi-variable type inference failed */
    @Override // com.google.android.material.transformation.ExpandableTransformationBehavior
    public final AnimatorSet b(View view, View view2, boolean z, boolean z2) {
        ObjectAnimator objectAnimatorOfFloat;
        ObjectAnimator objectAnimatorOfFloat2;
        ObjectAnimator objectAnimatorOfFloat3;
        ArrayList arrayList;
        ArrayList arrayList2;
        o80 o80Var;
        AnimatorSet animatorSetJ;
        ObjectAnimator objectAnimatorOfInt;
        o80 o80Var2;
        int i;
        ObjectAnimator objectAnimatorOfFloat4;
        ObjectAnimator objectAnimatorOfInt2;
        Property property = View.TRANSLATION_Y;
        Property property2 = View.TRANSLATION_X;
        o80 o80VarH = h(view2.getContext(), z);
        if (z) {
            this.g = view.getTranslationX();
            this.h = view.getTranslationY();
        }
        ArrayList arrayList3 = new ArrayList();
        ArrayList arrayList4 = new ArrayList();
        float elevation = ViewCompat.getElevation(view2) - ViewCompat.getElevation(view);
        if (z) {
            if (!z2) {
                view2.setTranslationZ(-elevation);
            }
            objectAnimatorOfFloat = ObjectAnimator.ofFloat(view2, (Property<View, Float>) View.TRANSLATION_Z, qf.HUE_RED);
        } else {
            objectAnimatorOfFloat = ObjectAnimator.ofFloat(view2, (Property<View, Float>) View.TRANSLATION_Z, -elevation);
        }
        o80VarH.timings.f("elevation").a(objectAnimatorOfFloat);
        arrayList3.add(objectAnimatorOfFloat);
        float fD = d(view, view2, o80VarH.positioning);
        float fE = e(view, view2, o80VarH.positioning);
        Pair pairC = c(fD, fE, z, o80VarH);
        y11 y11Var = (y11) pairC.first;
        y11 y11Var2 = (y11) pairC.second;
        RectF rectF = this.e;
        Rect rect = this.c;
        RectF rectF2 = this.d;
        if (z) {
            if (!z2) {
                view2.setTranslationX(-fD);
                view2.setTranslationY(-fE);
            }
            ObjectAnimator objectAnimatorOfFloat5 = ObjectAnimator.ofFloat(view2, (Property<View, Float>) property2, qf.HUE_RED);
            ObjectAnimator objectAnimatorOfFloat6 = ObjectAnimator.ofFloat(view2, (Property<View, Float>) property, qf.HUE_RED);
            float f = f(o80VarH, y11Var, -fD);
            float f2 = f(o80VarH, y11Var2, -fE);
            view2.getWindowVisibleDisplayFrame(rect);
            rectF2.set(rect);
            g(view2, rectF);
            rectF.offset(f, f2);
            rectF.intersect(rectF2);
            rectF2.set(rectF);
            objectAnimatorOfFloat3 = objectAnimatorOfFloat6;
            objectAnimatorOfFloat2 = objectAnimatorOfFloat5;
        } else {
            objectAnimatorOfFloat2 = ObjectAnimator.ofFloat(view2, (Property<View, Float>) property2, -fD);
            objectAnimatorOfFloat3 = ObjectAnimator.ofFloat(view2, (Property<View, Float>) property, -fE);
        }
        y11Var.a(objectAnimatorOfFloat2);
        y11Var2.a(objectAnimatorOfFloat3);
        arrayList3.add(objectAnimatorOfFloat2);
        arrayList3.add(objectAnimatorOfFloat3);
        float fWidth = rectF2.width();
        float fHeight = rectF2.height();
        float fD2 = d(view, view2, o80VarH.positioning);
        float fE2 = e(view, view2, o80VarH.positioning);
        Pair pairC2 = c(fD2, fE2, z, o80VarH);
        y11 y11Var3 = (y11) pairC2.first;
        y11 y11Var4 = (y11) pairC2.second;
        ObjectAnimator objectAnimatorOfFloat7 = ObjectAnimator.ofFloat(view, (Property<View, Float>) property2, z ? fD2 : this.g);
        if (!z) {
            fE2 = this.h;
        }
        ObjectAnimator objectAnimatorOfFloat8 = ObjectAnimator.ofFloat(view, (Property<View, Float>) property, fE2);
        y11Var3.a(objectAnimatorOfFloat7);
        y11Var4.a(objectAnimatorOfFloat8);
        arrayList3.add(objectAnimatorOfFloat7);
        arrayList3.add(objectAnimatorOfFloat8);
        boolean z3 = view2 instanceof in;
        if (z3 && (view instanceof ImageView)) {
            in inVar = (in) view2;
            Drawable drawable = ((ImageView) view).getDrawable();
            if (drawable == null) {
                arrayList = arrayList4;
            } else {
                drawable.mutate();
                if (z) {
                    if (!z2) {
                        drawable.setAlpha(p11.ACTION_MASK);
                    }
                    objectAnimatorOfInt2 = ObjectAnimator.ofInt(drawable, n00.DRAWABLE_ALPHA_COMPAT, 0);
                } else {
                    objectAnimatorOfInt2 = ObjectAnimator.ofInt(drawable, n00.DRAWABLE_ALPHA_COMPAT, p11.ACTION_MASK);
                }
                objectAnimatorOfInt2.addUpdateListener(new xe(view2, (byte) 3));
                o80VarH.timings.f("iconFade").a(objectAnimatorOfInt2);
                arrayList3.add(objectAnimatorOfInt2);
                c10 c10Var = new c10(inVar, drawable, (byte) 1);
                arrayList = arrayList4;
                arrayList.add(c10Var);
            }
        } else {
            arrayList = arrayList4;
        }
        if (z3) {
            in inVar2 = (in) view2;
            ic1 ic1Var = o80VarH.positioning;
            g(view, rectF2);
            rectF2.offset(this.g, this.h);
            g(view2, rectF);
            rectF.offset(-d(view, view2, ic1Var), qf.HUE_RED);
            float fCenterX = rectF2.centerX() - rectF.left;
            ic1 ic1Var2 = o80VarH.positioning;
            g(view, rectF2);
            rectF2.offset(this.g, this.h);
            g(view2, rectF);
            rectF.offset(qf.HUE_RED, -e(view, view2, ic1Var2));
            float fCenterY = rectF2.centerY() - rectF.top;
            FloatingActionButton floatingActionButton = (FloatingActionButton) view;
            if (ViewCompat.isLaidOut(floatingActionButton)) {
                rect.set(0, 0, floatingActionButton.getWidth(), floatingActionButton.getHeight());
                floatingActionButton.j(rect);
            }
            float fWidth2 = rect.width() / 2.0f;
            y11 y11VarF = o80VarH.timings.f("expansion");
            if (z) {
                if (!z2) {
                    inVar2.setRevealInfo(new hn(fCenterX, fCenterY, fWidth2));
                }
                if (z2) {
                    fWidth2 = inVar2.getRevealInfo().radius;
                }
                animatorSetJ = e03.j(inVar2, fCenterX, fCenterY, tx0.b(fCenterX, fCenterY, fWidth, fHeight));
                animatorSetJ.addListener(new bn(inVar2, (byte) 1));
                long j = y11VarF.a;
                int i2 = (int) fCenterX;
                int i3 = (int) fCenterY;
                if (j > 0) {
                    Animator animatorCreateCircularReveal = ViewAnimationUtils.createCircularReveal(view2, i2, i3, fWidth2, fWidth2);
                    animatorCreateCircularReveal.setStartDelay(0L);
                    animatorCreateCircularReveal.setDuration(j);
                    arrayList3.add(animatorCreateCircularReveal);
                }
                arrayList2 = arrayList;
                o80Var = o80VarH;
            } else {
                float f3 = inVar2.getRevealInfo().radius;
                AnimatorSet animatorSetJ2 = e03.j(inVar2, fCenterX, fCenterY, fWidth2);
                long j2 = y11VarF.a;
                int i4 = (int) fCenterX;
                int i5 = (int) fCenterY;
                if (j2 > 0) {
                    Animator animatorCreateCircularReveal2 = ViewAnimationUtils.createCircularReveal(view2, i4, i5, f3, f3);
                    animatorCreateCircularReveal2.setStartDelay(0L);
                    animatorCreateCircularReveal2.setDuration(j2);
                    arrayList3.add(animatorCreateCircularReveal2);
                }
                long j3 = y11VarF.a;
                long j4 = y11VarF.b;
                qv1 qv1Var = o80VarH.timings.a;
                int i6 = qv1Var.c;
                long jMax = 0;
                int i7 = 0;
                while (i7 < i6) {
                    y11 y11Var5 = (y11) qv1Var.h(i7);
                    jMax = Math.max(jMax, y11Var5.a + y11Var5.b);
                    i7++;
                    o80VarH = o80VarH;
                    arrayList = arrayList;
                }
                arrayList2 = arrayList;
                o80Var = o80VarH;
                long j5 = j3 + j4;
                if (j5 < jMax) {
                    Animator animatorCreateCircularReveal3 = ViewAnimationUtils.createCircularReveal(view2, i4, i5, fWidth2, fWidth2);
                    animatorCreateCircularReveal3.setStartDelay(j5);
                    animatorCreateCircularReveal3.setDuration(jMax - j5);
                    arrayList3.add(animatorCreateCircularReveal3);
                }
                animatorSetJ = animatorSetJ2;
            }
            y11VarF.a(animatorSetJ);
            arrayList3.add(animatorSetJ);
            arrayList = arrayList2;
            arrayList.add(new bn(inVar2, (byte) 0));
        } else {
            o80Var = o80VarH;
        }
        if (z3) {
            in inVar3 = (in) view2;
            ColorStateList backgroundTintList = ViewCompat.getBackgroundTintList(view);
            int colorForState = backgroundTintList != null ? backgroundTintList.getColorForState(view.getDrawableState(), backgroundTintList.getDefaultColor()) : 0;
            int i8 = 16777215 & colorForState;
            if (z) {
                if (!z2) {
                    inVar3.setCircularRevealScrimColor(colorForState);
                }
                objectAnimatorOfInt = ObjectAnimator.ofInt(inVar3, gn.CIRCULAR_REVEAL_SCRIM_COLOR, i8);
            } else {
                objectAnimatorOfInt = ObjectAnimator.ofInt(inVar3, gn.CIRCULAR_REVEAL_SCRIM_COLOR, colorForState);
            }
            objectAnimatorOfInt.setEvaluator(xa.b);
            o80Var2 = o80Var;
            o80Var2.timings.f(TypedValues.Custom.S_COLOR).a(objectAnimatorOfInt);
            arrayList3.add(objectAnimatorOfInt);
        } else {
            o80Var2 = o80Var;
        }
        if ((view2 instanceof ViewGroup) && !((view2 instanceof in) && dn.STRATEGY == 0)) {
            View viewFindViewById = view2.findViewById(pg1.mtrl_child_content_container);
            ViewGroup viewGroup = null;
            if (viewFindViewById != null) {
                if (viewFindViewById instanceof ViewGroup) {
                    viewGroup = (ViewGroup) viewFindViewById;
                }
            } else if ((view2 instanceof k42) || (view2 instanceof j42)) {
                View childAt = ((ViewGroup) view2).getChildAt(0);
                if (childAt instanceof ViewGroup) {
                    viewGroup = (ViewGroup) childAt;
                }
            } else {
                viewGroup = (ViewGroup) view2;
            }
            if (viewGroup == null) {
                i = 0;
            } else {
                if (z) {
                    if (!z2) {
                        cm.CHILDREN_ALPHA.set(viewGroup, Float.valueOf(qf.HUE_RED));
                    }
                    i = 0;
                    objectAnimatorOfFloat4 = ObjectAnimator.ofFloat(viewGroup, cm.CHILDREN_ALPHA, 1.0f);
                } else {
                    i = 0;
                    objectAnimatorOfFloat4 = ObjectAnimator.ofFloat(viewGroup, cm.CHILDREN_ALPHA, qf.HUE_RED);
                }
                o80Var2.timings.f("contentFade").a(objectAnimatorOfFloat4);
                arrayList3.add(objectAnimatorOfFloat4);
            }
        } else {
            i = 0;
        }
        AnimatorSet animatorSet = new AnimatorSet();
        m7.a(animatorSet, arrayList3);
        animatorSet.addListener(new n80(z, view2, view));
        int size = arrayList.size();
        for (int i9 = i; i9 < size; i9++) {
            animatorSet.addListener((Animator.AnimatorListener) arrayList.get(i9));
        }
        return animatorSet;
    }

    public final float d(View view, View view2, ic1 ic1Var) {
        float fCenterX;
        float fCenterX2;
        float f;
        RectF rectF = this.d;
        g(view, rectF);
        rectF.offset(this.g, this.h);
        RectF rectF2 = this.e;
        g(view2, rectF2);
        int i = ic1Var.gravity & 7;
        if (i == 1) {
            fCenterX = rectF2.centerX();
            fCenterX2 = rectF.centerX();
        } else {
            if (i != 3) {
                if (i != 5) {
                    f = qf.HUE_RED;
                } else {
                    fCenterX = rectF2.right;
                    fCenterX2 = rectF.right;
                }
                return f + ic1Var.xAdjustment;
            }
            fCenterX = rectF2.left;
            fCenterX2 = rectF.left;
        }
        f = fCenterX - fCenterX2;
        return f + ic1Var.xAdjustment;
    }

    public final float e(View view, View view2, ic1 ic1Var) {
        float fCenterY;
        float fCenterY2;
        float f;
        RectF rectF = this.d;
        g(view, rectF);
        rectF.offset(this.g, this.h);
        RectF rectF2 = this.e;
        g(view2, rectF2);
        int i = ic1Var.gravity & 112;
        if (i == 16) {
            fCenterY = rectF2.centerY();
            fCenterY2 = rectF.centerY();
        } else {
            if (i != 48) {
                if (i != 80) {
                    f = qf.HUE_RED;
                } else {
                    fCenterY = rectF2.bottom;
                    fCenterY2 = rectF.bottom;
                }
                return f + ic1Var.yAdjustment;
            }
            fCenterY = rectF2.top;
            fCenterY2 = rectF.top;
        }
        f = fCenterY - fCenterY2;
        return f + ic1Var.yAdjustment;
    }

    public final void g(View view, RectF rectF) {
        rectF.set(qf.HUE_RED, qf.HUE_RED, view.getWidth(), view.getHeight());
        int[] iArr = this.f;
        view.getLocationInWindow(iArr);
        rectF.offsetTo(iArr[0], iArr[1]);
        rectF.offset((int) (-view.getTranslationX()), (int) (-view.getTranslationY()));
    }

    public abstract o80 h(Context context, boolean z);

    @Override // com.google.android.material.transformation.ExpandableBehavior, androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public final boolean layoutDependsOn(CoordinatorLayout coordinatorLayout, View view, View view2) {
        if (view.getVisibility() == 8) {
            my1.k("This behavior cannot be attached to a GONE view. Set the view to INVISIBLE instead.");
            return false;
        }
        if (!(view2 instanceof FloatingActionButton)) {
            return false;
        }
        int expandedComponentIdHint = ((FloatingActionButton) view2).getExpandedComponentIdHint();
        return expandedComponentIdHint == 0 || expandedComponentIdHint == view.getId();
    }

    @Override // androidx.coordinatorlayout.widget.CoordinatorLayout.Behavior
    public final void onAttachedToLayoutParams(CoordinatorLayout.LayoutParams layoutParams) {
        if (layoutParams.dodgeInsetEdges == 0) {
            layoutParams.dodgeInsetEdges = 80;
        }
    }

    public FabTransformationBehavior(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.c = new Rect();
        this.d = new RectF();
        this.e = new RectF();
        this.f = new int[2];
    }
}
