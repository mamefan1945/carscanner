package androidx.work.impl.constraints;

import android.os.Build;
import androidx.work.Logger;
import androidx.work.impl.constraints.controllers.BatteryChargingController;
import androidx.work.impl.constraints.controllers.BatteryNotLowController;
import androidx.work.impl.constraints.controllers.ConstraintController;
import androidx.work.impl.constraints.controllers.NetworkConnectedController;
import androidx.work.impl.constraints.controllers.NetworkMeteredController;
import androidx.work.impl.constraints.controllers.NetworkNotRoamingController;
import androidx.work.impl.constraints.controllers.NetworkUnmeteredController;
import androidx.work.impl.constraints.controllers.StorageNotLowController;
import androidx.work.impl.constraints.trackers.Trackers;
import androidx.work.impl.model.WorkSpec;
import defpackage.ah2;
import defpackage.nb;
import defpackage.uo;
import defpackage.vs1;
import defpackage.wo;
import defpackage.xr;
import java.util.ArrayList;
import java.util.List;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkConstraintsTracker {
    public final List a;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public WorkConstraintsTracker(Trackers trackers) {
        this(nb.F(new ConstraintController[]{new BatteryChargingController(trackers.getBatteryChargingTracker()), new BatteryNotLowController(trackers.getBatteryNotLowTracker()), new StorageNotLowController(trackers.getStorageNotLowTracker()), new NetworkConnectedController(trackers.getNetworkStateTracker()), new NetworkUnmeteredController(trackers.getNetworkStateTracker()), new NetworkNotRoamingController(trackers.getNetworkStateTracker()), new NetworkMeteredController(trackers.getNetworkStateTracker()), Build.VERSION.SDK_INT >= 28 ? WorkConstraintsTrackerKt.NetworkRequestConstraintController(trackers.getContext()) : null}));
        trackers.getClass();
    }

    public final boolean areAllConstraintsMet(WorkSpec workSpec) {
        workSpec.getClass();
        ArrayList arrayList = new ArrayList();
        for (Object obj : this.a) {
            if (((ConstraintController) obj).isCurrentlyConstrained(workSpec)) {
                arrayList.add(obj);
            }
        }
        if (!arrayList.isEmpty()) {
            Logger.get().debug(WorkConstraintsTrackerKt.a, "Work " + workSpec.id + " constrained by " + uo.L(arrayList, null, null, null, new vs1((byte) 4), 31));
        }
        return arrayList.isEmpty();
    }

    public final Flow<ConstraintsState> track(WorkSpec workSpec) {
        workSpec.getClass();
        ArrayList arrayList = new ArrayList();
        for (Object obj : this.a) {
            if (((ConstraintController) obj).hasConstraint(workSpec)) {
                arrayList.add(obj);
            }
        }
        ArrayList arrayList2 = new ArrayList(wo.z(arrayList, 10));
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj2 = arrayList.get(i);
            i++;
            arrayList2.add(((ConstraintController) obj2).track(workSpec.constraints));
        }
        return ah2.l(new xr((Flow[]) uo.X(arrayList2).toArray(new Flow[0]), (byte) 3));
    }

    public WorkConstraintsTracker(List<? extends ConstraintController> list) {
        list.getClass();
        this.a = list;
    }
}
