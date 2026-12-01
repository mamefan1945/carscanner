package androidx.room;

import android.content.Context;
import android.os.RemoteException;
import android.util.Log;
import defpackage.ch;
import defpackage.iu1;
import defpackage.ju1;
import java.util.concurrent.atomic.AtomicBoolean;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m {
    public final String a;
    public final InvalidationTracker b;
    public final Context c;
    public final CoroutineScope d;
    public final AtomicBoolean e;
    public int f;
    public IMultiInstanceInvalidationService g;
    public final iu1 h;
    public final k i;
    public final j j;
    public final l k;

    public m(Context context, String str, InvalidationTracker invalidationTracker) {
        context.getClass();
        str.getClass();
        this.a = str;
        this.b = invalidationTracker;
        this.c = context.getApplicationContext();
        this.d = invalidationTracker.a.getCoroutineScope();
        this.e = new AtomicBoolean(true);
        this.h = ju1.a(0, ch.SUSPEND);
        this.i = new k(this, invalidationTracker.b);
        this.j = new j(this);
        this.k = new l(this);
    }

    public final void a() {
        if (this.e.compareAndSet(false, true)) {
            this.b.removeObserver(this.i);
            try {
                IMultiInstanceInvalidationService iMultiInstanceInvalidationService = this.g;
                if (iMultiInstanceInvalidationService != null) {
                    iMultiInstanceInvalidationService.unregisterCallback(this.j, this.f);
                }
            } catch (RemoteException e) {
                Log.w(Room.LOG_TAG, "Cannot unregister multi-instance invalidation callback", e);
            }
            this.c.unbindService(this.k);
        }
    }
}
