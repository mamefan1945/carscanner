package defpackage;

import android.graphics.Canvas;
import android.graphics.Region;
import android.os.Build;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fv extends gv {
    @Override // com.google.android.material.shape.MaterialShapeDrawable
    public final void drawStrokeShape(Canvas canvas) {
        if (this.y.v.isEmpty()) {
            super.drawStrokeShape(canvas);
            return;
        }
        canvas.save();
        int i = Build.VERSION.SDK_INT;
        ev evVar = this.y;
        if (i >= 26) {
            canvas.clipOutRect(evVar.v);
        } else {
            canvas.clipRect(evVar.v, Region.Op.DIFFERENCE);
        }
        super.drawStrokeShape(canvas);
        canvas.restore();
    }
}
