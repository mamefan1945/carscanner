package defpackage;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.widget.FrameLayout;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class an extends bx0 implements in {
    public final dn i;

    public an(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.i = new dn(this);
    }

    @Override // defpackage.in
    public final void a() {
        this.i.a();
    }

    @Override // defpackage.in
    public final void b() {
        dn dnVar = this.i;
        FrameLayout frameLayout = dnVar.b;
        if (dn.STRATEGY == 0) {
            dnVar.i = false;
            frameLayout.destroyDrawingCache();
            dnVar.d.setShader(null);
            frameLayout.invalidate();
        }
    }

    @Override // defpackage.in
    public final void c(Canvas canvas) {
        super.draw(canvas);
    }

    @Override // defpackage.in
    public final boolean d() {
        return super.isOpaque();
    }

    @Override // android.view.View
    public final void draw(Canvas canvas) {
        dn dnVar = this.i;
        if (dnVar != null) {
            dnVar.b(canvas);
        } else {
            super.draw(canvas);
        }
    }

    public Drawable getCircularRevealOverlayDrawable() {
        return this.i.g;
    }

    @Override // defpackage.in
    public int getCircularRevealScrimColor() {
        return this.i.e.getColor();
    }

    @Override // defpackage.in
    public hn getRevealInfo() {
        dn dnVar = this.i;
        hn hnVar = dnVar.f;
        if (hnVar == null) {
            return null;
        }
        hn hnVar2 = new hn(hnVar);
        if (hnVar2.radius == Float.MAX_VALUE) {
            float f = hnVar2.centerX;
            float f2 = hnVar2.centerY;
            FrameLayout frameLayout = dnVar.b;
            hnVar2.radius = tx0.b(f, f2, frameLayout.getWidth(), frameLayout.getHeight());
        }
        return hnVar2;
    }

    @Override // android.view.View
    public final boolean isOpaque() {
        dn dnVar = this.i;
        if (dnVar != null) {
            return dnVar.a.d() && !dnVar.d();
        }
        return super.isOpaque();
    }

    @Override // defpackage.in
    public void setCircularRevealOverlayDrawable(Drawable drawable) {
        dn dnVar = this.i;
        dnVar.g = drawable;
        dnVar.b.invalidate();
    }

    @Override // defpackage.in
    public void setCircularRevealScrimColor(int i) {
        dn dnVar = this.i;
        dnVar.e.setColor(i);
        dnVar.b.invalidate();
    }

    @Override // defpackage.in
    public void setRevealInfo(hn hnVar) {
        this.i.c(hnVar);
    }
}
