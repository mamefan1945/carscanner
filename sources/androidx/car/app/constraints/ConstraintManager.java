package androidx.car.app.constraints;

import android.content.res.Resources;
import android.os.RemoteException;
import android.util.Log;
import androidx.car.app.CarContext;
import androidx.car.app.HostCall;
import androidx.car.app.HostDispatcher;
import androidx.car.app.constraints.IConstraintHost;
import defpackage.bv0;
import defpackage.dh1;
import defpackage.pq;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintManager implements bv0 {
    public static final int CONTENT_LIMIT_TYPE_GRID = 1;
    public static final int CONTENT_LIMIT_TYPE_LIST = 0;
    public static final int CONTENT_LIMIT_TYPE_PANE = 4;
    public static final int CONTENT_LIMIT_TYPE_PLACE_LIST = 2;
    public static final int CONTENT_LIMIT_TYPE_ROUTE_LIST = 3;
    public final CarContext a;
    public final HostDispatcher b;

    public ConstraintManager(CarContext carContext, HostDispatcher hostDispatcher) {
        this.a = carContext;
        this.b = hostDispatcher;
    }

    public static ConstraintManager create(CarContext carContext, HostDispatcher hostDispatcher) {
        Objects.requireNonNull(carContext);
        Objects.requireNonNull(hostDispatcher);
        return new ConstraintManager(carContext, hostDispatcher);
    }

    public int getContentLimit(final int i) {
        Integer num;
        int i2;
        try {
            num = (Integer) this.b.dispatchForResult(CarContext.CONSTRAINT_SERVICE, "getContentLimit", new HostCall() { // from class: jr
                @Override // androidx.car.app.HostCall
                public final Object dispatch(Object obj) {
                    return Integer.valueOf(((IConstraintHost) obj).getContentLimit(i));
                }
            });
        } catch (RemoteException e) {
            Log.w("CarApp", "Failed to retrieve list limit from the host, using defaults", e);
            num = null;
        }
        if (num != null) {
            return num.intValue();
        }
        Resources resources = this.a.getResources();
        if (i == 1) {
            i2 = dh1.content_limit_grid;
        } else if (i == 2) {
            i2 = dh1.content_limit_place_list;
        } else if (i != 3) {
            i2 = i != 4 ? dh1.content_limit_list : dh1.content_limit_pane;
        } else {
            i2 = dh1.content_limit_route_list;
        }
        return resources.getInteger(i2);
    }

    public boolean isAppDrivenRefreshEnabled() {
        try {
            return Boolean.TRUE.equals((Boolean) this.b.dispatchForResult(CarContext.CONSTRAINT_SERVICE, "isAppDrivenRefreshEnabled", new pq((byte) 28)));
        } catch (RemoteException e) {
            Log.w("CarApp", "Failed to retrieve if the host supports appDriven Refresh, using defaults", e);
            return false;
        }
    }
}
