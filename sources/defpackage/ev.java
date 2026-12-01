package defpackage;

import android.graphics.RectF;
import android.graphics.drawable.Drawable;
import com.google.android.material.shape.MaterialShapeDrawable;
import com.google.android.material.shape.ShapeAppearanceModel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ev extends MaterialShapeDrawable.MaterialShapeDrawableState {
    public final RectF v;

    public ev(ev evVar) {
        super(evVar);
        this.v = evVar.v;
    }

    @Override // com.google.android.material.shape.MaterialShapeDrawable.MaterialShapeDrawableState, android.graphics.drawable.Drawable.ConstantState
    public final Drawable newDrawable() {
        fv fvVar = new fv(this);
        fvVar.y = this;
        fvVar.invalidateSelf();
        return fvVar;
    }

    public ev(ShapeAppearanceModel shapeAppearanceModel, RectF rectF) {
        super(shapeAppearanceModel, null);
        this.v = rectF;
    }
}
