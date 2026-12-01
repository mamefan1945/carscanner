package defpackage;

import android.graphics.Bitmap;
import android.os.Handler;
import android.os.Looper;
import android.os.SystemClock;
import com.bumptech.glide.Glide;
import com.bumptech.glide.RequestBuilder;
import com.bumptech.glide.RequestManager;
import com.bumptech.glide.gifdecoder.GifDecoder;
import com.bumptech.glide.load.Transformation;
import com.bumptech.glide.load.engine.DiskCacheStrategy;
import com.bumptech.glide.load.engine.bitmap_recycle.BitmapPool;
import com.bumptech.glide.request.RequestOptions;
import com.bumptech.glide.signature.ObjectKey;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.Util;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ig0 {
    public final GifDecoder a;
    public final Handler b;
    public final ArrayList c;
    public final RequestManager d;
    public final BitmapPool e;
    public boolean f;
    public boolean g;
    public boolean h;
    public RequestBuilder i;
    public fg0 j;
    public boolean k;
    public fg0 l;
    public Bitmap m;
    public Transformation n;
    public fg0 o;
    public int p;
    public int q;
    public int r;

    public ig0(Glide glide, GifDecoder gifDecoder, int i, int i2, Transformation transformation, Bitmap bitmap) {
        BitmapPool bitmapPool = glide.getBitmapPool();
        RequestManager requestManagerWith = Glide.with(glide.getContext());
        RequestBuilder requestBuilderApply = Glide.with(glide.getContext()).asBitmap().apply(RequestOptions.diskCacheStrategyOf(DiskCacheStrategy.NONE).useAnimationPool(true).skipMemoryCache(true).override(i, i2));
        this.c = new ArrayList();
        this.d = requestManagerWith;
        Handler handler = new Handler(Looper.getMainLooper(), new hg0(this, (byte) 0));
        this.e = bitmapPool;
        this.b = handler;
        this.i = requestBuilderApply;
        this.a = gifDecoder;
        c(transformation, bitmap);
    }

    public final void a() {
        if (!this.f || this.g) {
            return;
        }
        boolean z = this.h;
        GifDecoder gifDecoder = this.a;
        if (z) {
            Preconditions.checkArgument(this.o == null, "Pending target must be null when starting from the first frame");
            gifDecoder.resetFrameIndex();
            this.h = false;
        }
        fg0 fg0Var = this.o;
        if (fg0Var != null) {
            this.o = null;
            b(fg0Var);
            return;
        }
        this.g = true;
        long jUptimeMillis = SystemClock.uptimeMillis() + ((long) gifDecoder.getNextDelay());
        gifDecoder.advance();
        this.l = new fg0(this.b, gifDecoder.getCurrentFrameIndex(), jUptimeMillis);
        this.i.apply(RequestOptions.signatureOf(new ObjectKey(Double.valueOf(Math.random())))).mo20load((Object) gifDecoder).into(this.l);
    }

    public final void b(fg0 fg0Var) {
        this.g = false;
        boolean z = this.k;
        Handler handler = this.b;
        if (z) {
            handler.obtainMessage(2, fg0Var).sendToTarget();
            return;
        }
        if (!this.f) {
            if (this.h) {
                handler.obtainMessage(2, fg0Var).sendToTarget();
                return;
            } else {
                this.o = fg0Var;
                return;
            }
        }
        if (fg0Var.g != null) {
            Bitmap bitmap = this.m;
            if (bitmap != null) {
                this.e.put(bitmap);
                this.m = null;
            }
            fg0 fg0Var2 = this.j;
            this.j = fg0Var;
            ArrayList arrayList = this.c;
            for (int size = arrayList.size() - 1; size >= 0; size--) {
                ((gg0) arrayList.get(size)).onFrameReady();
            }
            if (fg0Var2 != null) {
                handler.obtainMessage(2, fg0Var2).sendToTarget();
            }
        }
        a();
    }

    public final void c(Transformation transformation, Bitmap bitmap) {
        this.n = (Transformation) Preconditions.checkNotNull(transformation);
        this.m = (Bitmap) Preconditions.checkNotNull(bitmap);
        this.i = this.i.apply(new RequestOptions().transform((Transformation<Bitmap>) transformation));
        this.p = Util.getBitmapByteSize(bitmap);
        this.q = bitmap.getWidth();
        this.r = bitmap.getHeight();
    }
}
