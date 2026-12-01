package defpackage;

import com.android.billingclient.api.a;
import java.util.concurrent.Executors;
import java.util.concurrent.ThreadFactory;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h81 implements ThreadFactory {
    public final /* synthetic */ byte a;
    public final Object b;
    public final AtomicInteger c;

    public h81(a aVar) {
        this.a = (byte) 1;
        this.b = Executors.defaultThreadFactory();
        this.c = new AtomicInteger(1);
    }

    @Override // java.util.concurrent.ThreadFactory
    public final Thread newThread(Runnable runnable) {
        byte b = this.a;
        Object obj = this.b;
        AtomicInteger atomicInteger = this.c;
        switch (b) {
            case 0:
                Thread threadNewThread = ((ThreadFactory) obj).newThread(new f2(runnable, (byte) 2));
                int andIncrement = atomicInteger.getAndIncrement();
                StringBuilder sb = new StringBuilder(String.valueOf(andIncrement).length() + 15);
                sb.append("GAC_Transform[");
                sb.append(andIncrement);
                sb.append("]");
                threadNewThread.setName(sb.toString());
                return threadNewThread;
            case 1:
                Thread threadNewThread2 = ((ThreadFactory) obj).newThread(runnable);
                threadNewThread2.setName("PlayBillingLibrary-" + atomicInteger.getAndIncrement());
                return threadNewThread2;
            default:
                return new Thread(runnable, "AdWorker(" + ((String) obj) + ") #" + atomicInteger.getAndIncrement());
        }
    }

    public h81() {
        this.a = (byte) 0;
        this.c = new AtomicInteger();
        this.b = Executors.defaultThreadFactory();
    }

    public h81(String str) {
        this.a = (byte) 2;
        this.b = str;
        this.c = new AtomicInteger(1);
    }
}
