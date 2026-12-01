package defpackage;

import android.database.sqlite.SQLiteDatabase;
import android.os.RemoteException;
import android.util.Log;
import android.view.MenuItem;
import android.view.ViewParent;
import androidx.activity.result.ActivityResultCallback;
import androidx.car.app.CarAppPermissionActivity;
import androidx.car.app.IOnRequestPermissionsListener;
import androidx.concurrent.futures.CallbackToFutureAdapter;
import androidx.customview.widget.Openable;
import androidx.navigation.NavController;
import androidx.navigation.ui.NavigationUI;
import androidx.work.DirectExecutor;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.Priority;
import com.google.android.datatransport.runtime.EventInternal;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.firebase.transport.LogEventDropped;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.Uploader;
import com.google.android.datatransport.runtime.scheduling.persistence.PersistedEvent;
import com.google.android.datatransport.runtime.scheduling.persistence.SQLiteEventStore;
import com.google.android.datatransport.runtime.synchronization.SynchronizationGuard;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.navigation.NavigationView;
import com.google.crypto.tink.internal.KeysetHandleInterface;
import com.google.crypto.tink.internal.PrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveWrapper;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.ListIterator;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicBoolean;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class nj implements ActivityResultCallback, NavigationView.OnNavigationItemSelectedListener, PrimitiveWrapper.PrimitiveFactory, zn1, SynchronizationGuard.CriticalSection, CallbackToFutureAdapter.Resolver {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ nj(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    @Override // androidx.concurrent.futures.CallbackToFutureAdapter.Resolver
    public Object a(CallbackToFutureAdapter.Completer completer) {
        Executor executor = (Executor) this.b;
        Function0 function0 = (Function0) this.c;
        AtomicBoolean atomicBoolean = new AtomicBoolean(false);
        completer.addCancellationListener(new ft0(atomicBoolean, (byte) 1), DirectExecutor.INSTANCE);
        executor.execute(new gt0(atomicBoolean, completer, function0, (byte) 1));
        return w82.INSTANCE;
    }

    @Override // defpackage.zn1
    public Object apply(Object obj) {
        SQLiteEventStore sQLiteEventStore = (SQLiteEventStore) this.b;
        TransportContext transportContext = (TransportContext) this.c;
        SQLiteDatabase sQLiteDatabase = (SQLiteDatabase) obj;
        Encoding encoding = SQLiteEventStore.f;
        kd kdVar = (kd) sQLiteEventStore.d;
        ArrayList arrayListM = sQLiteEventStore.m(sQLiteDatabase, transportContext, kdVar.c);
        for (Priority priority : Priority.values()) {
            if (priority != transportContext.getPriority()) {
                int size = kdVar.c - arrayListM.size();
                if (size <= 0) {
                    break;
                }
                arrayListM.addAll(sQLiteEventStore.m(sQLiteDatabase, transportContext.withPriority(priority), size));
            }
        }
        HashMap map = new HashMap();
        StringBuilder sb = new StringBuilder("event_id IN (");
        for (int i = 0; i < arrayListM.size(); i++) {
            sb.append(((PersistedEvent) arrayListM.get(i)).getId());
            if (i < arrayListM.size() - 1) {
                sb.append(',');
            }
        }
        sb.append(')');
        SQLiteEventStore.w(sQLiteDatabase.query("event_metadata", new String[]{"event_id", AppMeasurementSdk.ConditionalUserProperty.NAME, AppMeasurementSdk.ConditionalUserProperty.VALUE}, sb.toString(), null, null, null, null), new o2(map, (byte) 14));
        ListIterator listIterator = arrayListM.listIterator();
        while (listIterator.hasNext()) {
            PersistedEvent persistedEvent = (PersistedEvent) listIterator.next();
            if (map.containsKey(Long.valueOf(persistedEvent.getId()))) {
                EventInternal.Builder builder = persistedEvent.getEvent().toBuilder();
                for (ao1 ao1Var : (Set) map.get(Long.valueOf(persistedEvent.getId()))) {
                    builder.addMetadata(ao1Var.a, ao1Var.b);
                }
                listIterator.set(PersistedEvent.create(persistedEvent.getId(), persistedEvent.getTransportContext(), builder.build()));
            }
        }
        return arrayListM;
    }

    @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
    public Object b() {
        byte b = this.a;
        Object obj = this.c;
        Uploader uploader = (Uploader) this.b;
        switch (b) {
            case 4:
                uploader.c.recordSuccess((ArrayList) obj);
                break;
            default:
                for (Map.Entry entry : ((HashMap) obj).entrySet()) {
                    uploader.i.recordLogEventDropped(((Integer) entry.getValue()).intValue(), LogEventDropped.Reason.INVALID_PAYLOD, (String) entry.getKey());
                }
                break;
        }
        return null;
    }

    @Override // com.google.crypto.tink.internal.PrimitiveWrapper.PrimitiveFactory
    public Object c(KeysetHandleInterface.Entry entry) {
        return ((PrimitiveRegistry) this.b).getPrimitive(entry.getKey(), ((PrimitiveWrapper) this.c).getInputPrimitiveClass());
    }

    @Override // androidx.activity.result.ActivityResultCallback
    public void onActivityResult(Object obj) {
        CarAppPermissionActivity carAppPermissionActivity = (CarAppPermissionActivity) this.b;
        IOnRequestPermissionsListener iOnRequestPermissionsListener = (IOnRequestPermissionsListener) this.c;
        int i = CarAppPermissionActivity.b;
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = new ArrayList();
        for (Map.Entry entry : ((Map) obj).entrySet()) {
            Boolean bool = (Boolean) entry.getValue();
            if (bool == null || !bool.booleanValue()) {
                arrayList2.add((String) entry.getKey());
            } else {
                arrayList.add((String) entry.getKey());
            }
        }
        try {
            iOnRequestPermissionsListener.onRequestPermissionsResult((String[]) arrayList.toArray(new String[0]), (String[]) arrayList2.toArray(new String[0]));
        } catch (RemoteException e) {
            Log.e("CarApp", "CarAppService dead when accepting/rejecting permissions", e);
        }
        carAppPermissionActivity.finish();
    }

    @Override // com.google.android.material.navigation.NavigationView.OnNavigationItemSelectedListener
    public boolean onNavigationItemSelected(MenuItem menuItem) {
        NavController navController = (NavController) this.b;
        NavigationView navigationView = (NavigationView) this.c;
        NavigationUI navigationUI = NavigationUI.INSTANCE;
        menuItem.getClass();
        boolean zOnNavDestinationSelected = NavigationUI.onNavDestinationSelected(menuItem, navController);
        if (zOnNavDestinationSelected) {
            ViewParent parent = navigationView.getParent();
            if (parent instanceof Openable) {
                ((Openable) parent).close();
                return zOnNavDestinationSelected;
            }
            BottomSheetBehavior<?> bottomSheetBehaviorFindBottomSheetBehavior = NavigationUI.findBottomSheetBehavior(navigationView);
            if (bottomSheetBehaviorFindBottomSheetBehavior != null) {
                bottomSheetBehaviorFindBottomSheetBehavior.setState(5);
            }
        }
        return zOnNavDestinationSelected;
    }
}
