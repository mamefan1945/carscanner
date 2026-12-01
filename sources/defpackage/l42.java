package defpackage;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.RectF;
import android.view.animation.Animation;
import android.view.animation.AnimationUtils;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l42 implements n42, nd2, b20 {
    public final int a;

    @Override // defpackage.n42
    public void a(Canvas canvas, Paint paint, RectF rectF) {
        float f = this.a;
        canvas.drawRoundRect(rectF, f, f, paint);
    }

    @Override // defpackage.nd2
    public Animation b(Context context) {
        return AnimationUtils.loadAnimation(context, this.a);
    }

    @Override // defpackage.b20
    public int d(Context context, String str, boolean z) {
        return 0;
    }

    @Override // defpackage.b20
    public int e(Context context, String str) {
        return this.a;
    }
}
