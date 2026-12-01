package androidx.core.app;

import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.b2;
import defpackage.d72;
import defpackage.jj1;
import defpackage.s71;
import defpackage.t71;
import defpackage.u71;
import defpackage.v71;
import defpackage.w71;
import java.time.Duration;
import java.time.Instant;
import java.time.LocalDate;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w extends NotificationCompat.Style {
    public static final int METRIC_INDEX_NONE = -1;
    public final ArrayList d = new ArrayList();
    public int e = 0;

    @Override // androidx.core.app.NotificationCompat.Style
    public final void addCompatExtras(Bundle bundle) {
        super.addCompatExtras(bundle);
        if (Build.VERSION.SDK_INT >= 37) {
            return;
        }
        ArrayList<? extends Parcelable> arrayList = new ArrayList<>();
        ArrayList arrayList2 = this.d;
        int size = arrayList2.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList2.get(i);
            i++;
            v vVar = (v) obj;
            Bundle bundle2 = new Bundle();
            u71 u71Var = vVar.a;
            Bundle bundle3 = new Bundle();
            if (u71Var instanceof v71) {
                bundle3.putInt("_type", 1);
            } else if (u71Var instanceof s71) {
                bundle3.putInt("_type", 2);
            } else if (u71Var instanceof t71) {
                bundle3.putInt("_type", 3);
            } else if (u71Var instanceof t) {
                bundle3.putInt("_type", 4);
            } else if (u71Var instanceof s) {
                bundle3.putInt("_type", 5);
            } else {
                if (!(u71Var instanceof u)) {
                    throw new AssertionError("Impossible MetricValue subclass: " + u71Var);
                }
                bundle3.putInt("_type", 6);
            }
            u71Var.a(bundle3);
            bundle2.putBundle(AppMeasurementSdk.ConditionalUserProperty.VALUE, bundle3);
            bundle2.putString("label", vVar.b);
            bundle2.putInt("semanticStyle", vVar.c);
            arrayList.add(bundle2);
        }
        bundle.putParcelableArrayList("android.metrics", arrayList);
        bundle.putInt("android.metrics.criticalIndex", this.e);
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        if (this.d.isEmpty()) {
            jj1.h("A MetricStyle must have at least one Metric");
        } else if (Build.VERSION.SDK_INT >= 37) {
            notificationBuilderWithBuilderAccessor.getBuilder().setStyle(w71.d(this));
        }
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void clearCompatExtraKeys(Bundle bundle) {
        super.clearCompatExtraKeys(bundle);
        bundle.remove("android.metrics");
        bundle.remove("android.metrics.criticalIndex");
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof w)) {
            return false;
        }
        w wVar = (w) obj;
        if (this == wVar) {
            return true;
        }
        return Objects.equals(this.d, wVar.d) && this.e == wVar.e;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final String getClassName() {
        return "androidx.core.app.NotificationCompat$MetricStyle";
    }

    public final int hashCode() {
        return Objects.hash(this.d, Integer.valueOf(this.e));
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void restoreFromCompatExtras(Bundle bundle) {
        u71 v71Var;
        super.restoreFromCompatExtras(bundle);
        ArrayList arrayList = this.d;
        arrayList.clear();
        ArrayList arrayListM = d72.m(Bundle.class, bundle, "android.metrics");
        if (arrayListM != null) {
            int size = arrayListM.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayListM.get(i);
                i++;
                Bundle bundle2 = (Bundle) obj;
                if (bundle2 != null) {
                    Bundle bundle3 = bundle2.getBundle(AppMeasurementSdk.ConditionalUserProperty.VALUE);
                    v vVar = null;
                    if (bundle3 != null) {
                        switch (bundle3.getInt("_type")) {
                            case 1:
                                Instant instantOfEpochMilli = bundle3.containsKey("zeroTime") ? Instant.ofEpochMilli(bundle3.getLong("zeroTime")) : null;
                                Long lValueOf = bundle3.containsKey("zeroElapsedRealtime") ? Long.valueOf(bundle3.getLong("zeroElapsedRealtime")) : null;
                                Duration durationOfMillis = bundle3.containsKey("pausedDuration") ? Duration.ofMillis(bundle3.getLong("pausedDuration")) : null;
                                v71Var = (instantOfEpochMilli != null || lValueOf != null || durationOfMillis != null) ? new v71(instantOfEpochMilli, lValueOf, durationOfMillis, bundle3.getBoolean("countDown"), bundle3.getInt("format")) : null;
                                break;
                            case 2:
                                LocalDate localDateOfEpochDay = bundle3.containsKey(AppMeasurementSdk.ConditionalUserProperty.VALUE) ? LocalDate.ofEpochDay(bundle3.getLong(AppMeasurementSdk.ConditionalUserProperty.VALUE)) : null;
                                v71Var = localDateOfEpochDay == null ? null : new s71(localDateOfEpochDay, bundle3.getInt("format", 0));
                                break;
                            case 3:
                                LocalTime localTimeOfSecondOfDay = bundle3.containsKey(AppMeasurementSdk.ConditionalUserProperty.VALUE) ? LocalTime.ofSecondOfDay(bundle3.getLong(AppMeasurementSdk.ConditionalUserProperty.VALUE)) : null;
                                v71Var = localTimeOfSecondOfDay == null ? null : new t71(localTimeOfSecondOfDay);
                                break;
                            case 4:
                                v71Var = new t(bundle3.getInt(AppMeasurementSdk.ConditionalUserProperty.VALUE), bundle3.getString("unit"));
                                break;
                            case 5:
                                v71Var = new s(bundle3.getString("unit"), bundle3.getFloat(AppMeasurementSdk.ConditionalUserProperty.VALUE), bundle3.getInt("minDigits", 0), bundle3.getInt("maxDigits", 2));
                                break;
                            case 6:
                                v71Var = new u(bundle3.getString(AppMeasurementSdk.ConditionalUserProperty.VALUE, ""), bundle3.getString("unit"));
                                break;
                            default:
                                v71Var = null;
                                break;
                        }
                        if (v71Var != null) {
                            vVar = new v(v71Var, bundle2.getString("label"), bundle2.getInt("semanticStyle", 0));
                        }
                    }
                    if (vVar != null) {
                        arrayList.add(vVar);
                    }
                }
            }
        }
        this.e = bundle.getInt("android.metrics.criticalIndex", 0);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("MetricStyle{mMetrics=");
        sb.append(this.d);
        sb.append(", mCriticalMetric=");
        return b2.r(sb, "}", this.e);
    }
}
