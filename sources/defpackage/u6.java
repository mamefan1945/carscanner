package defpackage;

import android.view.View;
import androidx.constraintlayout.core.SolverVariable;
import androidx.core.view.ViewCompat;
import androidx.recyclerview.widget.RecyclerView;
import androidx.room.util.TableInfo;
import com.google.android.gms.ads.RequestConfiguration;
import java.util.Comparator;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u6 implements Comparator {
    public final /* synthetic */ byte a;

    public /* synthetic */ u6(byte b) {
        this.a = b;
    }

    @Override // java.util.Comparator
    public final int compare(Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                return ((int[]) obj)[0] - ((int[]) obj2)[0];
            case 1:
                float z = ViewCompat.getZ((View) obj);
                float z2 = ViewCompat.getZ((View) obj2);
                if (z > z2) {
                    return -1;
                }
                return z < z2 ? 1 : 0;
            case 2:
                rf0 rf0Var = (rf0) obj;
                rf0 rf0Var2 = (rf0) obj2;
                RecyclerView recyclerView = rf0Var.view;
                if ((recyclerView == null) == (rf0Var2.view == null)) {
                    boolean z3 = rf0Var.neededNextFrame;
                    if (z3 == rf0Var2.neededNextFrame) {
                        int i = rf0Var2.viewVelocity - rf0Var.viewVelocity;
                        if (i != 0) {
                            return i;
                        }
                        int i2 = rf0Var.distanceToItem - rf0Var2.distanceToItem;
                        if (i2 != 0) {
                            return i2;
                        }
                        return 0;
                    }
                    if (!z3) {
                        return 1;
                    }
                } else if (recyclerView == null) {
                    return 1;
                }
                return -1;
            case 3:
                return Integer.compare(((up0) obj).a, ((up0) obj2).a);
            case 4:
                return ((Comparable) obj).compareTo((Comparable) obj2);
            case 5:
                return ((SolverVariable) obj).id - ((SolverVariable) obj2).id;
            case 6:
                return ia3.c((Integer) ((Map.Entry) obj).getKey(), (Integer) ((Map.Entry) obj2).getKey());
            case 7:
                return ia3.c((Integer) ((Map.Entry) obj).getKey(), (Integer) ((Map.Entry) obj2).getKey());
            case 8:
                return ia3.c(((TableInfo.Column) obj).name, ((TableInfo.Column) obj2).name);
            case 9:
                return ia3.c(((TableInfo.Index) obj).name, ((TableInfo.Index) obj2).name);
            case 10:
                return ((View) obj).getTop() - ((View) obj2).getTop();
            case 11:
                return ((pc2) obj).b - ((pc2) obj2).b;
            default:
                List list = RequestConfiguration.zza;
                return list.indexOf((String) obj) - list.indexOf((String) obj2);
        }
    }
}
