package defpackage;

import android.graphics.RectF;
import android.view.View;
import com.google.android.material.navigation.NavigationView;
import com.google.android.material.shape.ShapeAppearanceModel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cu1 extends bu1 {
    public boolean f = false;
    public float g = qf.HUE_RED;

    public cu1(NavigationView navigationView) {
        d(navigationView);
    }

    private void d(View view) {
        view.setOutlineProvider(new fm(this, (byte) 1));
    }

    @Override // defpackage.bu1
    public final void a(NavigationView navigationView) {
        ShapeAppearanceModel shapeAppearanceModel;
        ShapeAppearanceModel shapeAppearanceModel2;
        ShapeAppearanceModel shapeAppearanceModel3 = this.c;
        this.g = shapeAppearanceModel3 != null ? shapeAppearanceModel3.f.getCornerSize(this.d) : 0.0f;
        boolean z = false;
        if ((this.d.isEmpty() || (shapeAppearanceModel2 = this.c) == null) ? false : shapeAppearanceModel2.isRoundRect(this.d)) {
            z = true;
        } else if (!this.d.isEmpty() && (shapeAppearanceModel = this.c) != null && this.b && !shapeAppearanceModel.isRoundRect(this.d)) {
            ShapeAppearanceModel shapeAppearanceModel4 = this.c;
            if ((shapeAppearanceModel4.getTopLeftCorner() instanceof ym1) && (shapeAppearanceModel4.getTopRightCorner() instanceof ym1) && (shapeAppearanceModel4.getBottomLeftCorner() instanceof ym1) && (shapeAppearanceModel4.getBottomRightCorner() instanceof ym1)) {
                float cornerSize = this.c.getTopLeftCornerSize().getCornerSize(this.d);
                float cornerSize2 = this.c.getTopRightCornerSize().getCornerSize(this.d);
                float cornerSize3 = this.c.getBottomLeftCornerSize().getCornerSize(this.d);
                float cornerSize4 = this.c.getBottomRightCornerSize().getCornerSize(this.d);
                if (cornerSize == qf.HUE_RED && cornerSize3 == qf.HUE_RED && cornerSize2 == cornerSize4) {
                    RectF rectF = this.d;
                    rectF.set(rectF.left - cornerSize2, rectF.top, rectF.right, rectF.bottom);
                    this.g = cornerSize2;
                } else if (cornerSize == qf.HUE_RED && cornerSize2 == qf.HUE_RED && cornerSize3 == cornerSize4) {
                    RectF rectF2 = this.d;
                    rectF2.set(rectF2.left, rectF2.top - cornerSize3, rectF2.right, rectF2.bottom);
                    this.g = cornerSize3;
                } else if (cornerSize2 == qf.HUE_RED && cornerSize4 == qf.HUE_RED && cornerSize == cornerSize3) {
                    RectF rectF3 = this.d;
                    rectF3.set(rectF3.left, rectF3.top, rectF3.right + cornerSize, rectF3.bottom);
                    this.g = cornerSize;
                } else if (cornerSize3 == qf.HUE_RED && cornerSize4 == qf.HUE_RED && cornerSize == cornerSize2) {
                    RectF rectF4 = this.d;
                    rectF4.set(rectF4.left, rectF4.top, rectF4.right, rectF4.bottom + cornerSize);
                    this.g = cornerSize;
                }
                z = true;
            }
        }
        this.f = z;
        navigationView.setClipToOutline(!b());
        if (b()) {
            navigationView.invalidate();
        } else {
            navigationView.invalidateOutline();
        }
    }

    @Override // defpackage.bu1
    public final boolean b() {
        return !this.f || this.a;
    }
}
