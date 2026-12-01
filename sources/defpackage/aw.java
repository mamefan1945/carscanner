package defpackage;

import android.os.Handler;
import android.os.Looper;
import com.bumptech.glide.load.data.DataRewinder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class aw implements DataRewinder, yl3 {
    public static aw b;
    public final Object a;

    public aw() {
        this.a = new Object();
        new Handler(Looper.getMainLooper(), new hg0(this, (byte) 1));
    }

    public void a() {
        synchronized (this.a) {
        }
    }

    @Override // com.bumptech.glide.load.data.DataRewinder
    public Object rewindAndGet() {
        return this.a;
    }

    @Override // defpackage.yl3
    public Object zzb() {
        return this.a;
    }

    @Override // com.bumptech.glide.load.data.DataRewinder
    public void cleanup() {
    }
}
