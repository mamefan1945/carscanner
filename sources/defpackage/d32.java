package defpackage;

import androidx.concurrent.futures.AbstractResolvableFuture;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.concurrent.ExecutionException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d32 implements Runnable {
    public final /* synthetic */ byte a;
    public final ListenableFuture b;
    public final gj c;

    public /* synthetic */ d32(ListenableFuture listenableFuture, gj gjVar, byte b) {
        this.a = b;
        this.b = listenableFuture;
        this.c = gjVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        gj gjVar = this.c;
        ListenableFuture listenableFuture = this.b;
        switch (b) {
            case 0:
                if (listenableFuture.isCancelled()) {
                    gjVar.q(null);
                    return;
                }
                boolean z = false;
                while (true) {
                    try {
                        try {
                            Object obj = listenableFuture.get();
                            if (z) {
                                Thread.currentThread().interrupt();
                            }
                            gjVar.resumeWith(obj);
                            return;
                        } catch (InterruptedException unused) {
                            z = true;
                        } catch (Throwable th) {
                            if (z) {
                                Thread.currentThread().interrupt();
                            }
                            throw th;
                        }
                    } catch (ExecutionException e) {
                        Throwable cause = e.getCause();
                        cause.getClass();
                        gjVar.resumeWith(new rl1(cause));
                        return;
                    }
                }
                break;
            default:
                if (listenableFuture.isCancelled()) {
                    gjVar.q(null);
                    return;
                }
                try {
                    gjVar.resumeWith(AbstractResolvableFuture.g(listenableFuture));
                    return;
                } catch (ExecutionException e2) {
                    Throwable cause2 = e2.getCause();
                    cause2.getClass();
                    gjVar.resumeWith(new rl1(cause2));
                    return;
                }
        }
    }
}
