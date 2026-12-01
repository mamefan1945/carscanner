package defpackage;

import android.graphics.Rect;
import androidx.window.layout.FoldingFeature;
import androidx.window.layout.WindowLayoutInfo;
import androidx.window.layout.a;
import androidx.window.sidecar.SidecarDeviceState;
import androidx.window.sidecar.SidecarDisplayFeature;
import androidx.window.sidecar.SidecarWindowLayoutInfo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zu1 {
    public static final uu1 Companion = new uu1();
    public final pa2 a;

    public zu1() {
        pa2 pa2Var = pa2.QUIET;
        pa2Var.getClass();
        this.a = pa2Var;
    }

    public static boolean a(SidecarDisplayFeature sidecarDisplayFeature, SidecarDisplayFeature sidecarDisplayFeature2) {
        if (im0.c(sidecarDisplayFeature, sidecarDisplayFeature2)) {
            return true;
        }
        if (sidecarDisplayFeature == null || sidecarDisplayFeature2 == null || sidecarDisplayFeature.getType() != sidecarDisplayFeature2.getType()) {
            return false;
        }
        return im0.c(sidecarDisplayFeature.getRect(), sidecarDisplayFeature2.getRect());
    }

    public static boolean b(List list, List list2) {
        if (list == list2) {
            return true;
        }
        if (list != null && list2 != null && list.size() == list2.size()) {
            int size = list.size();
            for (int i = 0; i < size; i++) {
                if (a((SidecarDisplayFeature) list.get(i), (SidecarDisplayFeature) list2.get(i))) {
                }
            }
            return true;
        }
        return false;
    }

    public final WindowLayoutInfo c(SidecarWindowLayoutInfo sidecarWindowLayoutInfo, SidecarDeviceState sidecarDeviceState) {
        if (sidecarWindowLayoutInfo == null) {
            return new WindowLayoutInfo(y40.INSTANCE);
        }
        SidecarDeviceState sidecarDeviceState2 = new SidecarDeviceState();
        Companion.getClass();
        uu1.d(sidecarDeviceState2, uu1.b(sidecarDeviceState));
        return new WindowLayoutInfo(d(uu1.c(sidecarWindowLayoutInfo), sidecarDeviceState2));
    }

    public final ArrayList d(List list, SidecarDeviceState sidecarDeviceState) {
        list.getClass();
        ArrayList arrayList = new ArrayList();
        Iterator it = list.iterator();
        while (it.hasNext()) {
            a aVarE = e((SidecarDisplayFeature) it.next(), sidecarDeviceState);
            if (aVarE != null) {
                arrayList.add(aVarE);
            }
        }
        return arrayList;
    }

    public final a e(SidecarDisplayFeature sidecarDisplayFeature, SidecarDeviceState sidecarDeviceState) {
        sh0 sh0Var;
        FoldingFeature.State state;
        sidecarDisplayFeature.getClass();
        SidecarDisplayFeature sidecarDisplayFeature2 = (SidecarDisplayFeature) zw1.a(ax1.Companion, sidecarDisplayFeature, "zu1", this.a).b("Type must be either TYPE_FOLD or TYPE_HINGE", vu1.INSTANCE).b("Feature bounds must not be 0", wu1.INSTANCE).b("TYPE_FOLD must have 0 area", xu1.INSTANCE).b("Feature be pinned to either left or top", yu1.INSTANCE).a();
        if (sidecarDisplayFeature2 == null) {
            return null;
        }
        int type = sidecarDisplayFeature2.getType();
        if (type == 1) {
            sh0.Companion.getClass();
            sh0Var = sh0.b;
        } else {
            if (type != 2) {
                return null;
            }
            sh0.Companion.getClass();
            sh0Var = sh0.c;
        }
        Companion.getClass();
        int iB = uu1.b(sidecarDeviceState);
        if (iB == 0 || iB == 1) {
            return null;
        }
        if (iB == 2) {
            state = FoldingFeature.State.HALF_OPENED;
        } else {
            if (iB != 3 && iB == 4) {
                return null;
            }
            state = FoldingFeature.State.FLAT;
        }
        Rect rect = sidecarDisplayFeature.getRect();
        rect.getClass();
        return new a(new ug(rect), sh0Var, state);
    }
}
