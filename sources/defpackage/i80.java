package defpackage;

import android.app.Activity;
import android.content.Context;
import androidx.window.extensions.layout.WindowLayoutComponent;
import androidx.window.extensions.layout.WindowLayoutInfo;
import androidx.window.layout.adapter.extensions.MulticastConsumer;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class i80 implements we2 {
    public final WindowLayoutComponent a;
    public final hs b;
    public final ReentrantLock c = new ReentrantLock();
    public final LinkedHashMap d = new LinkedHashMap();
    public final LinkedHashMap e = new LinkedHashMap();
    public final LinkedHashMap f = new LinkedHashMap();

    public i80(WindowLayoutComponent windowLayoutComponent, hs hsVar) {
        this.a = windowLayoutComponent;
        this.b = hsVar;
    }

    @Override // defpackage.we2
    public void a(r2 r2Var) {
        LinkedHashMap linkedHashMap = this.d;
        LinkedHashMap linkedHashMap2 = this.e;
        ReentrantLock reentrantLock = this.c;
        reentrantLock.lock();
        try {
            Context context = (Context) linkedHashMap2.get(r2Var);
            if (context == null) {
                reentrantLock.unlock();
                return;
            }
            MulticastConsumer multicastConsumer = (MulticastConsumer) linkedHashMap.get(context);
            if (multicastConsumer == null) {
                reentrantLock.unlock();
                return;
            }
            LinkedHashSet linkedHashSet = multicastConsumer.d;
            ReentrantLock reentrantLock2 = multicastConsumer.b;
            reentrantLock2.lock();
            try {
                linkedHashSet.remove(r2Var);
                reentrantLock2.unlock();
                linkedHashMap2.remove(r2Var);
                if (linkedHashSet.isEmpty()) {
                    linkedHashMap.remove(context);
                    gs gsVar = (gs) this.f.remove(multicastConsumer);
                    if (gsVar != null) {
                        gsVar.a.invoke(gsVar.b, gsVar.c);
                    }
                }
                reentrantLock.unlock();
            } catch (Throwable th) {
                reentrantLock2.unlock();
                throw th;
            }
        } catch (Throwable th2) {
            reentrantLock.unlock();
            throw th2;
        }
    }

    @Override // defpackage.we2
    public void b(Context context, wa waVar, r2 r2Var) {
        w82 w82Var;
        LinkedHashMap linkedHashMap = this.d;
        ReentrantLock reentrantLock = this.c;
        reentrantLock.lock();
        try {
            MulticastConsumer multicastConsumer = (MulticastConsumer) linkedHashMap.get(context);
            LinkedHashMap linkedHashMap2 = this.e;
            if (multicastConsumer != null) {
                multicastConsumer.a(r2Var);
                linkedHashMap2.put(r2Var, context);
                w82Var = w82.INSTANCE;
            } else {
                w82Var = null;
            }
            if (w82Var == null) {
                MulticastConsumer multicastConsumer2 = new MulticastConsumer(context);
                linkedHashMap.put(context, multicastConsumer2);
                linkedHashMap2.put(r2Var, context);
                multicastConsumer2.a(r2Var);
                if (!(context instanceof Activity)) {
                    multicastConsumer2.accept(new WindowLayoutInfo(y40.INSTANCE));
                } else {
                    this.f.put(multicastConsumer2, this.b.c(this.a, pj1.a(WindowLayoutInfo.class), (Activity) context, new h80(1, multicastConsumer2, MulticastConsumer.class, "accept", "accept(Landroidx/window/extensions/layout/WindowLayoutInfo;)V", 0)));
                }
            }
        } finally {
            reentrantLock.unlock();
        }
    }
}
