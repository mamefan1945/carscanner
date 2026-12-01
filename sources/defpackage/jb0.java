package defpackage;

import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Typeface;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.load.ResourceDecoder;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPoolAdapter;
import com.bumptech.glide.load.resource.bitmap.BitmapResource;
import com.microsoft.maui.PlatformLogger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jb0 implements ResourceDecoder {
    public static final PlatformLogger b = new PlatformLogger("FontModelResDecoder");
    public final BitmapPoolAdapter a = new BitmapPoolAdapter();

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final Resource decode(Object obj, int i, int i2, Options options) {
        fb0 fb0Var = (fb0) obj;
        Paint paint = new Paint();
        float f = fb0Var.c;
        String str = fb0Var.b;
        paint.setTextSize(f);
        paint.setAntiAlias(true);
        paint.setColor(fb0Var.a);
        paint.setTextAlign(Paint.Align.LEFT);
        Typeface typeface = fb0Var.d;
        if (typeface != null) {
            paint.setTypeface(typeface);
        }
        int iMeasureText = (int) (paint.measureText(str) + 0.5f);
        float f2 = (int) ((-paint.ascent()) + 0.5f);
        int iDescent = (int) (paint.descent() + f2 + 0.5f);
        Bitmap.Config config = Bitmap.Config.ARGB_8888;
        BitmapPoolAdapter bitmapPoolAdapter = this.a;
        Bitmap bitmap = bitmapPoolAdapter.get(iMeasureText, iDescent, config);
        new Canvas(bitmap).drawText(str, qf.HUE_RED, f2, paint);
        PlatformLogger platformLogger = b;
        if (platformLogger.isVerboseLoggable) {
            platformLogger.v(fb0Var.toString());
        }
        return new BitmapResource(bitmap, bitmapPoolAdapter);
    }

    @Override // com.bumptech.glide.load.ResourceDecoder
    public final boolean handles(Object obj, Options options) {
        return true;
    }
}
