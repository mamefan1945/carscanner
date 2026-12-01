package defpackage;

import android.graphics.Bitmap;
import android.graphics.drawable.AnimatedImageDrawable;
import android.graphics.drawable.Drawable;
import com.bumptech.glide.load.engine.Resource;
import com.bumptech.glide.util.Util;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w6 implements Resource {
    public final /* synthetic */ byte a;
    public final Object b;

    public /* synthetic */ w6(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public final Object get() {
        switch (this.a) {
            case 0:
                return (AnimatedImageDrawable) this.b;
            case 1:
                return (AnimatedImageDrawable) this.b;
            default:
                return (Bitmap) this.b;
        }
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public final Class getResourceClass() {
        switch (this.a) {
            case 0:
                return Drawable.class;
            case 1:
                return Drawable.class;
            default:
                return Bitmap.class;
        }
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public final int getSize() {
        int intrinsicHeight;
        int bytesPerPixel;
        switch (this.a) {
            case 0:
                intrinsicHeight = ((AnimatedImageDrawable) this.b).getIntrinsicHeight() * ((AnimatedImageDrawable) this.b).getIntrinsicWidth();
                bytesPerPixel = Util.getBytesPerPixel(Bitmap.Config.ARGB_8888);
                break;
            case 1:
                intrinsicHeight = ((AnimatedImageDrawable) this.b).getIntrinsicHeight() * ((AnimatedImageDrawable) this.b).getIntrinsicWidth();
                bytesPerPixel = Util.getBytesPerPixel(Bitmap.Config.ARGB_8888);
                break;
            default:
                return Util.getBitmapByteSize((Bitmap) this.b);
        }
        return bytesPerPixel * intrinsicHeight * 2;
    }

    @Override // com.bumptech.glide.load.engine.Resource
    public final void recycle() {
        switch (this.a) {
            case 0:
                ((AnimatedImageDrawable) this.b).stop();
                ((AnimatedImageDrawable) this.b).clearAnimationCallbacks();
                break;
            case 1:
                ((AnimatedImageDrawable) this.b).stop();
                ((AnimatedImageDrawable) this.b).clearAnimationCallbacks();
                break;
        }
    }

    private final void a() {
    }
}
