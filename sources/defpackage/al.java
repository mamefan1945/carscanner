package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.graphics.Matrix;
import android.view.View;
import androidx.core.view.ViewCompat;
import androidx.transition.ChangeTransform;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class al extends AnimatorListenerAdapter {
    public boolean a;
    public final Matrix b = new Matrix();
    public final boolean c;
    public final boolean d;
    public final View e;
    public final cl f;
    public final bl g;
    public final Matrix h;

    public al(View view, cl clVar, bl blVar, Matrix matrix, boolean z, boolean z2) {
        this.c = z;
        this.d = z2;
        this.e = view;
        this.f = clVar;
        this.g = blVar;
        this.h = matrix;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationCancel(Animator animator) {
        this.a = true;
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        boolean z = this.a;
        cl clVar = this.f;
        View view = this.e;
        if (!z) {
            if (this.c && this.d) {
                Matrix matrix = this.b;
                matrix.set(this.h);
                view.setTag(mg1.transition_transform, matrix);
                float f = clVar.a;
                float f2 = clVar.b;
                float f3 = clVar.c;
                float f4 = clVar.d;
                float f5 = clVar.e;
                float f6 = clVar.f;
                float f7 = clVar.g;
                float f8 = clVar.h;
                String[] strArr = ChangeTransform.S;
                view.setTranslationX(f);
                view.setTranslationY(f2);
                ViewCompat.setTranslationZ(view, f3);
                view.setScaleX(f4);
                view.setScaleY(f5);
                view.setRotationX(f6);
                view.setRotationY(f7);
                view.setRotation(f8);
            } else {
                view.setTag(mg1.transition_transform, null);
                view.setTag(mg1.parent_matrix, null);
            }
        }
        ud2.a.q(view, null);
        float f9 = clVar.a;
        float f10 = clVar.b;
        float f11 = clVar.c;
        float f12 = clVar.d;
        float f13 = clVar.e;
        float f14 = clVar.f;
        float f15 = clVar.g;
        float f16 = clVar.h;
        String[] strArr2 = ChangeTransform.S;
        view.setTranslationX(f9);
        view.setTranslationY(f10);
        ViewCompat.setTranslationZ(view, f11);
        view.setScaleX(f12);
        view.setScaleY(f13);
        view.setRotationX(f14);
        view.setRotationY(f15);
        view.setRotation(f16);
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorPauseListener
    public final void onAnimationPause(Animator animator) {
        Matrix matrix = this.g.a;
        Matrix matrix2 = this.b;
        matrix2.set(matrix);
        int i = mg1.transition_transform;
        View view = this.e;
        view.setTag(i, matrix2);
        cl clVar = this.f;
        float f = clVar.a;
        float f2 = clVar.b;
        float f3 = clVar.c;
        float f4 = clVar.d;
        float f5 = clVar.e;
        float f6 = clVar.f;
        float f7 = clVar.g;
        float f8 = clVar.h;
        String[] strArr = ChangeTransform.S;
        view.setTranslationX(f);
        view.setTranslationY(f2);
        ViewCompat.setTranslationZ(view, f3);
        view.setScaleX(f4);
        view.setScaleY(f5);
        view.setRotationX(f6);
        view.setRotationY(f7);
        view.setRotation(f8);
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorPauseListener
    public final void onAnimationResume(Animator animator) {
        String[] strArr = ChangeTransform.S;
        View view = this.e;
        view.setTranslationX(qf.HUE_RED);
        view.setTranslationY(qf.HUE_RED);
        ViewCompat.setTranslationZ(view, qf.HUE_RED);
        view.setScaleX(1.0f);
        view.setScaleY(1.0f);
        view.setRotationX(qf.HUE_RED);
        view.setRotationY(qf.HUE_RED);
        view.setRotation(qf.HUE_RED);
    }
}
