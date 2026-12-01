package defpackage;

import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class g33 implements s43 {
    public final /* synthetic */ u43 zza;
    public final /* synthetic */ String zzb;
    public final /* synthetic */ int zzc;
    public final /* synthetic */ long zzd;

    public /* synthetic */ g33(u43 u43Var, String str, int i, long j) {
        this.zza = u43Var;
        this.zzb = str;
        this.zzc = i;
        this.zzd = j;
    }

    @Override // defpackage.s43
    public final Object a() {
        int i;
        final u43 u43Var = this.zza;
        String str = this.zzb;
        int i2 = this.zzc;
        long j = this.zzd;
        u43Var.getClass();
        final List listAsList = Arrays.asList(str);
        n43 n43Var = (n43) ((Map) u43Var.c(new s43() { // from class: o33
            @Override // defpackage.s43
            public final Object a() {
                u43 u43Var2 = u43Var;
                List list = listAsList;
                u43Var2.getClass();
                HashMap map = new HashMap();
                for (n43 n43Var2 : u43Var2.d.values()) {
                    String str2 = n43Var2.c.a;
                    if (list.contains(str2)) {
                        n43 n43Var3 = (n43) map.get(str2);
                        if ((n43Var3 == null ? -1 : n43Var3.a) < n43Var2.a) {
                            map.put(str2, n43Var2);
                        }
                    }
                }
                return map;
            }
        })).get(str);
        if (n43Var == null || (i = n43Var.c.d) == 5 || i == 6 || i == 4) {
            u43.f.b(b2.q("Could not find pack ", str, " while trying to complete it"), new Object[0]);
        }
        iu2 iu2Var = u43Var.a;
        if (iu2Var.c(i2, str, j).exists()) {
            iu2.g(iu2Var.c(i2, str, j));
        }
        n43Var.c.d = 4;
        return null;
    }
}
