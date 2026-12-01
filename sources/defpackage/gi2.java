package defpackage;

import androidx.work.DirectExecutor;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.concurrent.ExecutionException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class gi2 {
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("WorkerWrapper");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    public static final Object a(ListenableFuture listenableFuture, ListenableWorker listenableWorker, b02 b02Var) throws Throwable {
        V v;
        try {
            byte b = 0;
            if (!listenableFuture.isDone()) {
                gj gjVar = new gj(1, pl0.v(b02Var));
                gjVar.v();
                listenableFuture.addListener(new d32(listenableFuture, gjVar, b), DirectExecutor.INSTANCE);
                gjVar.g(new fi2(listenableWorker, listenableFuture));
                return gjVar.u();
            }
            while (true) {
                try {
                    v = listenableFuture.get();
                    break;
                } catch (InterruptedException unused) {
                    b = 1;
                } catch (Throwable th) {
                    if (b != 0) {
                        Thread.currentThread().interrupt();
                    }
                    throw th;
                }
            }
            if (b != 0) {
                Thread.currentThread().interrupt();
            }
            return v;
        } catch (ExecutionException e) {
            Throwable cause = e.getCause();
            cause.getClass();
            throw cause;
        }
    }
}
