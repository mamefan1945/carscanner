package androidx.concurrent.futures;

import com.google.common.util.concurrent.ListenableFuture;
import defpackage.n;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CallbackToFutureAdapter {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Completer<T> {
        public Object a;
        public b b;
        public ResolvableFuture c = ResolvableFuture.create();
        public boolean d;

        public void addCancellationListener(Runnable runnable, Executor executor) {
            ResolvableFuture resolvableFuture = this.c;
            if (resolvableFuture != null) {
                resolvableFuture.addListener(runnable, executor);
            }
        }

        public final void finalize() {
            ResolvableFuture resolvableFuture;
            b bVar = this.b;
            if (bVar != null) {
                a aVar = bVar.b;
                if (!aVar.isDone()) {
                    aVar.setException(new n("The completer object was garbage collected - this future would otherwise never complete. The tag was: " + this.a, (byte) 2));
                }
            }
            if (this.d || (resolvableFuture = this.c) == null) {
                return;
            }
            resolvableFuture.set(null);
        }

        public boolean set(T t) {
            this.d = true;
            b bVar = this.b;
            boolean z = bVar != null && bVar.b.set(t);
            if (z) {
                this.a = null;
                this.b = null;
                this.c = null;
            }
            return z;
        }

        public boolean setCancelled() {
            this.d = true;
            b bVar = this.b;
            boolean z = bVar != null && bVar.b.cancel(true);
            if (z) {
                this.a = null;
                this.b = null;
                this.c = null;
            }
            return z;
        }

        public boolean setException(Throwable th) {
            this.d = true;
            b bVar = this.b;
            boolean z = bVar != null && bVar.b.setException(th);
            if (z) {
                this.a = null;
                this.b = null;
                this.c = null;
            }
            return z;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface Resolver<T> {
        Object a(Completer completer);
    }

    private CallbackToFutureAdapter() {
    }

    public static <T> ListenableFuture<T> getFuture(Resolver<T> resolver) {
        Completer completer = new Completer();
        b bVar = new b(completer);
        completer.b = bVar;
        completer.a = resolver.getClass();
        try {
            Object objA = resolver.a(completer);
            if (objA == null) {
                return bVar;
            }
            completer.a = objA;
            return bVar;
        } catch (Exception e) {
            bVar.b.setException(e);
            return bVar;
        }
    }
}
