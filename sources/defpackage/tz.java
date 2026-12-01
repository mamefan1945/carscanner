package defpackage;

import java.util.concurrent.Executor;
import kotlin.coroutines.h;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tz implements Executor {
    public final at dispatcher;

    public tz(at atVar) {
        this.dispatcher = atVar;
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        at atVar = this.dispatcher;
        h hVar = h.INSTANCE;
        if (pz.c(atVar, hVar)) {
            pz.b(this.dispatcher, hVar, runnable);
        } else {
            runnable.run();
        }
    }

    public final String toString() {
        return this.dispatcher.toString();
    }
}
