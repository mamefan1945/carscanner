package defpackage;

import android.os.Handler;
import android.os.Looper;
import com.bumptech.glide.load.engine.Resource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class il1 {
    public boolean a;
    public final Handler b = new Handler(Looper.getMainLooper(), new ff((byte) 2));

    public final synchronized void a(Resource resource, boolean z) {
        try {
            if (this.a || z) {
                this.b.obtainMessage(1, resource).sendToTarget();
            } else {
                this.a = true;
                resource.recycle();
                this.a = false;
            }
        } catch (Throwable th) {
            throw th;
        }
    }
}
