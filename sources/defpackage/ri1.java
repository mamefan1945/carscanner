package defpackage;

import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ri1 implements Serializable {
    public static final ri1 c = new ri1(cv.c, cv.b);
    public final cv a;
    public final cv b;

    public ri1(cv cvVar, cv cvVar2) {
        cvVar.getClass();
        this.a = cvVar;
        cvVar2.getClass();
        this.b = cvVar2;
        if (cvVar.b(cvVar2) > 0 || cvVar == cv.b || cvVar2 == cv.c) {
            StringBuilder sb = new StringBuilder(16);
            cvVar.e(sb);
            sb.append("..");
            cvVar2.g(sb);
            jj1.h("Invalid range: ".concat(sb.toString()));
            throw null;
        }
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof ri1)) {
            return false;
        }
        ri1 ri1Var = (ri1) obj;
        return this.a.equals(ri1Var.a) && this.b.equals(ri1Var.b);
    }

    public final int hashCode() {
        return this.b.hashCode() + (this.a.hashCode() * 31);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(16);
        this.a.e(sb);
        sb.append("..");
        this.b.g(sb);
        return sb.toString();
    }
}
