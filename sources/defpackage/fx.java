package defpackage;

import androidx.car.app.IOnDoneCallback;
import androidx.car.app.utils.f;
import androidx.lifecycle.Lifecycle;
import androidx.work.Configuration;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkGenerationalId;
import com.google.android.datatransport.TransportScheduleCallback;
import com.google.android.datatransport.runtime.EventInternal;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.backends.TransportBackend;
import com.google.android.datatransport.runtime.scheduling.DefaultScheduler;
import java.util.Iterator;
import java.util.List;
import java.util.logging.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class fx implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;
    public final /* synthetic */ Object e;

    public /* synthetic */ fx(Object obj, Object obj2, Object obj3, Object obj4, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
        this.e = obj4;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Object obj = this.e;
        Object obj2 = this.d;
        Object obj3 = this.c;
        Object obj4 = this.b;
        switch (b) {
            case 0:
                DefaultScheduler defaultScheduler = (DefaultScheduler) obj4;
                TransportContext transportContext = (TransportContext) obj3;
                TransportScheduleCallback transportScheduleCallback = (TransportScheduleCallback) obj2;
                EventInternal eventInternal = (EventInternal) obj;
                Logger logger = DefaultScheduler.f;
                try {
                    TransportBackend transportBackendA = defaultScheduler.c.a(transportContext.getBackendName());
                    if (transportBackendA == null) {
                        String str = "Transport backend '" + transportContext.getBackendName() + "' is not registered";
                        logger.warning(str);
                        new IllegalArgumentException(str);
                        transportScheduleCallback.getClass();
                    } else {
                        defaultScheduler.e.runCriticalSection(new gx((Object) defaultScheduler, (Object) transportContext, (Object) transportBackendA.b(eventInternal), (byte) 0));
                        transportScheduleCallback.getClass();
                    }
                } catch (Exception e) {
                    logger.warning("Error scheduling event " + e.getMessage());
                    transportScheduleCallback.getClass();
                    return;
                }
                break;
            case 1:
                Lifecycle lifecycle = (Lifecycle) obj4;
                IOnDoneCallback iOnDoneCallback = (IOnDoneCallback) obj3;
                String str2 = (String) obj2;
                rk1 rk1Var = (rk1) obj;
                if (lifecycle != null && lifecycle.getCurrentState().isAtLeast(Lifecycle.State.CREATED)) {
                    f.b(iOnDoneCallback, str2, rk1Var);
                } else {
                    f.f(iOnDoneCallback, str2, new IllegalStateException("Lifecycle is not at least created when dispatching " + rk1Var));
                }
                break;
            default:
                List list = (List) obj4;
                WorkGenerationalId workGenerationalId = (WorkGenerationalId) obj3;
                Configuration configuration = (Configuration) obj2;
                WorkDatabase workDatabase = (WorkDatabase) obj;
                Iterator it = list.iterator();
                while (it.hasNext()) {
                    ((xq1) it.next()).cancel(workGenerationalId.getWorkSpecId());
                }
                ar1.b(configuration, workDatabase, list);
                break;
        }
    }
}
