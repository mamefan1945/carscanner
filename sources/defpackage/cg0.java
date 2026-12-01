package defpackage;

import android.graphics.Canvas;
import android.graphics.Matrix;
import android.view.View;
import android.view.ViewGroup;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cg0 extends ViewGroup implements zf0 {
    public static final /* synthetic */ int g = 0;
    public ViewGroup a;
    public View b;
    public final View c;
    public int d;
    public Matrix e;
    public final av f;

    public cg0(View view) {
        super(view.getContext());
        this.f = new av(this);
        this.c = view;
        setWillNotDraw(false);
        setClipChildren(false);
        setLayerType(2, null);
    }

    public static void setGhostView(View view, cg0 cg0Var) {
        view.setTag(mg1.ghost_view, cg0Var);
    }

    @Override // defpackage.zf0
    public final void a(View view, ViewGroup viewGroup) {
        this.a = viewGroup;
        this.b = view;
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        View view = this.c;
        setGhostView(view, this);
        view.getViewTreeObserver().addOnPreDrawListener(this.f);
        ud2.c(4, view);
        if (view.getParent() != null) {
            ((View) view.getParent()).invalidate();
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onDetachedFromWindow() {
        View view = this.c;
        view.getViewTreeObserver().removeOnPreDrawListener(this.f);
        ud2.c(0, view);
        setGhostView(view, null);
        if (view.getParent() != null) {
            ((View) view.getParent()).invalidate();
        }
        super.onDetachedFromWindow();
    }

    @Override // android.view.View
    public final void onDraw(Canvas canvas) {
        nr2.b(canvas, true);
        canvas.setMatrix(this.e);
        View view = this.c;
        ud2.c(0, view);
        view.invalidate();
        ud2.c(4, view);
        drawChild(canvas, view, getDrawingTime());
        nr2.b(canvas, false);
    }

    public void setMatrix(Matrix matrix) {
        this.e = matrix;
    }

    @Override // android.view.View, defpackage.zf0
    public void setVisibility(int i) {
        super.setVisibility(i);
        int i2 = mg1.ghost_view;
        View view = this.c;
        if (((cg0) view.getTag(i2)) == this) {
            ud2.c(i == 0 ? 4 : 0, view);
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final void onLayout(boolean z, int i, int i2, int i3, int i4) {
    }
}
