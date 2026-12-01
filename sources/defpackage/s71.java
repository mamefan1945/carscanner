package defpackage;

import android.os.Bundle;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import java.time.LocalDate;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s71 extends u71 {
    public static final int FORMAT_AUTOMATIC = 0;
    public static final int FORMAT_LONG_DATE = 1;
    public static final int FORMAT_SHORT_DATE = 2;
    public final LocalDate a;
    public final int b;

    public s71(LocalDate localDate, int i) {
        this.a = wg0.r(localDate);
        nc1.b(i >= 0 && i <= 2, "Invalid format: %s", Integer.valueOf(i));
        this.b = i;
    }

    @Override // defpackage.u71
    public final void a(Bundle bundle) {
        bundle.putLong(AppMeasurementSdk.ConditionalUserProperty.VALUE, this.a.toEpochDay());
        bundle.putInt("format", this.b);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof s71)) {
            return false;
        }
        s71 s71Var = (s71) obj;
        if (this == s71Var) {
            return true;
        }
        return Objects.equals(this.a, s71Var.a) && this.b == s71Var.b;
    }

    public final int hashCode() {
        return Objects.hash(this.a, Integer.valueOf(this.b));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder(s71.class.getSimpleName());
        sb.append("{mValue=");
        sb.append(this.a);
        sb.append(", mFormat=");
        return b2.r(sb, "}", this.b);
    }
}
