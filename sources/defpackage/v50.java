package defpackage;

import com.bumptech.glide.request.ResourceCallback;
import com.bumptech.glide.util.Executors;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v50 implements Runnable {
    public final /* synthetic */ byte a;
    public final ResourceCallback b;
    public final /* synthetic */ y50 c;

    public /* synthetic */ v50(y50 y50Var, ResourceCallback resourceCallback, byte b) {
        this.a = b;
        this.c = y50Var;
        this.b = resourceCallback;
    }

    private final void a() {
        synchronized (this.b.getLock()) {
            synchronized (this.c) {
                try {
                    if (this.c.a.a.contains(new w50(this.b, Executors.directExecutor()))) {
                        y50 y50Var = this.c;
                        try {
                            this.b.onLoadFailed(y50Var.s);
                        } catch (Throwable th) {
                            throw new vi(th);
                        }
                    }
                    this.c.c();
                } catch (Throwable th2) {
                    throw th2;
                }
            }
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                a();
                return;
            default:
                synchronized (this.b.getLock()) {
                    synchronized (this.c) {
                        try {
                            if (this.c.a.a.contains(new w50(this.b, Executors.directExecutor()))) {
                                this.c.u.a();
                                y50 y50Var = this.c;
                                try {
                                    this.b.onResourceReady(y50Var.u, y50Var.q, y50Var.x);
                                    this.c.j(this.b);
                                } catch (Throwable th) {
                                    throw new vi(th);
                                }
                            }
                            this.c.c();
                        } catch (Throwable th2) {
                            throw th2;
                        }
                    }
                }
                return;
        }
    }
}
