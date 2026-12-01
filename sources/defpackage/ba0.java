package defpackage;

import android.animation.ValueAnimator;
import android.graphics.Matrix;
import com.google.android.material.floatingactionbutton.FloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ba0 implements ValueAnimator.AnimatorUpdateListener {
    public final /* synthetic */ float a;
    public final /* synthetic */ float b;
    public final /* synthetic */ float c;
    public final /* synthetic */ float d;
    public final /* synthetic */ float e;
    public final /* synthetic */ float f;
    public final /* synthetic */ float g;
    public final /* synthetic */ Matrix h;
    public final /* synthetic */ fa0 i;

    public ba0(fa0 fa0Var, float f, float f2, float f3, float f4, float f5, float f6, float f7, Matrix matrix) {
        this.i = fa0Var;
        this.a = f;
        this.b = f2;
        this.c = f3;
        this.d = f4;
        this.e = f5;
        this.f = f6;
        this.g = f7;
        this.h = matrix;
    }

    @Override // android.animation.ValueAnimator.AnimatorUpdateListener
    public final void onAnimationUpdate(ValueAnimator valueAnimator) {
        float fFloatValue = ((Float) valueAnimator.getAnimatedValue()).floatValue();
        fa0 fa0Var = this.i;
        FloatingActionButton floatingActionButton = fa0Var.u;
        floatingActionButton.setAlpha(k7.b(this.a, this.b, qf.HUE_RED, 0.2f, fFloatValue));
        float f = this.c;
        float f2 = this.d;
        floatingActionButton.setScaleX(k7.a(f, f2, fFloatValue));
        floatingActionButton.setScaleY(k7.a(this.e, f2, fFloatValue));
        float f3 = this.f;
        float f4 = this.g;
        fa0Var.o = k7.a(f3, f4, fFloatValue);
        float fA = k7.a(f3, f4, fFloatValue);
        Matrix matrix = this.h;
        fa0Var.a(fA, matrix);
        floatingActionButton.setImageMatrix(matrix);
    }
}
