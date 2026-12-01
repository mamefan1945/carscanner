package defpackage;

import androidx.concurrent.futures.CallbackToFutureAdapter;
import java.util.concurrent.atomic.AtomicBoolean;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gt0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ AtomicBoolean b;
    public final /* synthetic */ CallbackToFutureAdapter.Completer c;
    public final /* synthetic */ Function0 d;

    public /* synthetic */ gt0(AtomicBoolean atomicBoolean, CallbackToFutureAdapter.Completer completer, Function0 function0, byte b) {
        this.a = b;
        this.b = atomicBoolean;
        this.c = completer;
        this.d = function0;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Function0 function0 = this.d;
        CallbackToFutureAdapter.Completer completer = this.c;
        AtomicBoolean atomicBoolean = this.b;
        switch (b) {
            case 0:
                if (!atomicBoolean.get()) {
                    try {
                        completer.set(function0.invoke());
                    } catch (Throwable th) {
                        completer.setException(th);
                        return;
                    }
                    break;
                }
                break;
            default:
                if (!atomicBoolean.get()) {
                    try {
                        completer.set(function0.invoke());
                    } catch (Throwable th2) {
                        completer.setException(th2);
                    }
                    break;
                }
                break;
        }
    }
}
