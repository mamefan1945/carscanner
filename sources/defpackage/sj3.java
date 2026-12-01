package defpackage;

import java.io.IOException;
import java.util.Collections;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sj3 {
    public static final /* synthetic */ int c = 0;
    public final dl3 a = new dl3();
    public boolean b;

    static {
        new sj3(0);
    }

    public sj3(int i) {
        a();
        a();
    }

    public static void b(ij3 ij3Var, ll3 ll3Var, int i, Object obj) throws IOException {
        if (ll3Var == ll3.zzj) {
            ij3Var.r(i, 3);
            ((cj3) obj).a(ij3Var);
            ij3Var.r(i, 4);
            return;
        }
        ij3Var.r(i, ll3Var.b);
        vl3 vl3Var = vl3.zza;
        switch (ll3Var.ordinal()) {
            case 0:
                ij3Var.n(Double.doubleToRawLongBits(((Double) obj).doubleValue()));
                break;
            case 1:
                ij3Var.l(Float.floatToRawIntBits(((Float) obj).floatValue()));
                break;
            case 2:
                ij3Var.v(((Long) obj).longValue());
                break;
            case 3:
                ij3Var.v(((Long) obj).longValue());
                break;
            case 4:
                ij3Var.p(((Integer) obj).intValue());
                break;
            case 5:
                ij3Var.n(((Long) obj).longValue());
                break;
            case 6:
                ij3Var.l(((Integer) obj).intValue());
                break;
            case 7:
                byte bBooleanValue = ((Boolean) obj).booleanValue();
                if (ij3Var.f == ij3Var.e) {
                    ij3Var.d();
                }
                byte[] bArr = ij3Var.d;
                int i2 = ij3Var.f;
                bArr[i2] = bBooleanValue;
                ij3Var.f = i2 + 1;
                break;
            case 8:
                if (!(obj instanceof hj3)) {
                    ij3Var.q((String) obj);
                } else {
                    ij3Var.j((hj3) obj);
                }
                break;
            case 9:
                ((cj3) obj).a(ij3Var);
                break;
            case 10:
                cj3 cj3Var = (cj3) obj;
                ij3Var.t(cj3Var.c());
                cj3Var.a(ij3Var);
                break;
            case 11:
                if (!(obj instanceof hj3)) {
                    byte[] bArr2 = (byte[]) obj;
                    int length = bArr2.length;
                    ij3Var.t(length);
                    ij3Var.w(length, bArr2);
                } else {
                    ij3Var.j((hj3) obj);
                }
                break;
            case 12:
                ij3Var.t(((Integer) obj).intValue());
                break;
            case 13:
                ij3Var.p(((Integer) obj).intValue());
                break;
            case 14:
                ij3Var.l(((Integer) obj).intValue());
                break;
            case 15:
                ij3Var.n(((Long) obj).longValue());
                break;
            case 16:
                int iIntValue = ((Integer) obj).intValue();
                ij3Var.t((iIntValue >> 31) ^ (iIntValue + iIntValue));
                break;
            case 17:
                long jLongValue = ((Long) obj).longValue();
                ij3Var.v((jLongValue >> 63) ^ (jLongValue + jLongValue));
                break;
        }
    }

    public final void a() {
        if (this.b) {
            return;
        }
        dl3 dl3Var = this.a;
        int i = dl3Var.b;
        for (int i2 = 0; i2 < i; i2++) {
            Object obj = dl3Var.c(i2).b;
            if (obj instanceof vj3) {
                ((vj3) obj).j();
            }
        }
        Iterator it = dl3Var.a().iterator();
        while (it.hasNext()) {
            Object value = ((Map.Entry) it.next()).getValue();
            if (value instanceof vj3) {
                ((vj3) value).j();
            }
        }
        if (!dl3Var.d) {
            if (dl3Var.b > 0) {
                dl3Var.c(0).a.getClass();
                ui2.a();
                return;
            } else {
                Iterator it2 = dl3Var.a().iterator();
                if (it2.hasNext()) {
                    ((Map.Entry) it2.next()).getKey().getClass();
                    ui2.a();
                    return;
                }
            }
        }
        if (!dl3Var.d) {
            dl3Var.c = dl3Var.c.isEmpty() ? Collections.EMPTY_MAP : Collections.unmodifiableMap(dl3Var.c);
            dl3Var.f = dl3Var.f.isEmpty() ? Collections.EMPTY_MAP : Collections.unmodifiableMap(dl3Var.f);
            dl3Var.d = true;
        }
        this.b = true;
    }

    public final Object clone() {
        sj3 sj3Var = new sj3();
        dl3 dl3Var = this.a;
        if (dl3Var.b > 0) {
            dl3Var.c(0).a.getClass();
            ui2.a();
            return null;
        }
        Iterator it = dl3Var.a().iterator();
        if (!it.hasNext()) {
            return sj3Var;
        }
        Map.Entry entry = (Map.Entry) it.next();
        if (entry.getKey() != null) {
            ui2.a();
            return null;
        }
        entry.getValue();
        throw null;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof sj3) {
            return this.a.equals(((sj3) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public sj3() {
    }
}
