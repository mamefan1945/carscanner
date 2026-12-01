package androidx.work;

import android.os.Build;
import androidx.work.impl.model.WorkSpec;
import defpackage.dm0;
import defpackage.e1;
import defpackage.hu0;
import defpackage.jj1;
import defpackage.pb;
import defpackage.ty1;
import defpackage.uo;
import defpackage.up1;
import defpackage.wo;
import defpackage.wv0;
import defpackage.yx;
import defpackage.zx;
import java.time.Duration;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Set;
import java.util.UUID;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class WorkRequest {
    public static final Companion Companion = new Companion(0);
    public static final long DEFAULT_BACKOFF_DELAY_MILLIS = 30000;
    public static final long MAX_BACKOFF_MILLIS = 18000000;
    public static final long MIN_BACKOFF_MILLIS = 10000;
    public final UUID a;
    public final WorkSpec b;
    public final LinkedHashSet c;

    public WorkRequest(UUID uuid, WorkSpec workSpec, LinkedHashSet linkedHashSet) {
        this.a = uuid;
        this.b = workSpec;
        this.c = linkedHashSet;
    }

    public UUID getId() {
        return this.a;
    }

    public final String getStringId() {
        String string = getId().toString();
        string.getClass();
        return string;
    }

    public final Set<String> getTags() {
        return this.c;
    }

    public final WorkSpec getWorkSpec() {
        return this.b;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Builder<B extends Builder<B, ?>, W extends WorkRequest> {
        public boolean a;
        public UUID b;
        public WorkSpec c;
        public final LinkedHashSet d;

        public Builder(Class cls) {
            UUID uuidRandomUUID = UUID.randomUUID();
            uuidRandomUUID.getClass();
            this.b = uuidRandomUUID;
            String string = this.b.toString();
            string.getClass();
            this.c = new WorkSpec(string, cls.getName());
            String[] strArr = {cls.getName()};
            LinkedHashSet linkedHashSet = new LinkedHashSet(wv0.B(1));
            linkedHashSet.add(strArr[0]);
            this.d = linkedHashSet;
        }

        public abstract WorkRequest a();

        public final B addTag(String str) {
            str.getClass();
            this.d.add(str);
            return (B) b();
        }

        public abstract Builder b();

        public final W build() {
            List listB;
            W w = (W) a();
            Constraints constraints = this.c.constraints;
            byte b = 1;
            boolean z = (Build.VERSION.SDK_INT >= 24 && constraints.hasContentUriTriggers()) || constraints.requiresBatteryNotLow() || constraints.requiresCharging() || constraints.requiresDeviceIdle();
            WorkSpec workSpec = this.c;
            if (workSpec.expedited) {
                if (z) {
                    jj1.h("Expedited jobs only support network and storage constraints");
                    return null;
                }
                if (workSpec.initialDelay > 0) {
                    jj1.h("Expedited jobs cannot be delayed");
                    return null;
                }
            }
            String traceTag = workSpec.getTraceTag();
            if (traceTag == null) {
                WorkSpec workSpec2 = this.c;
                Companion companion = WorkRequest.Companion;
                String str = workSpec2.workerClassName;
                companion.getClass();
                String[] strArr = {"."};
                str.getClass();
                String str2 = strArr[0];
                if (str2.length() > 0) {
                    listB = ty1.B(str2, str);
                } else {
                    List listAsList = Arrays.asList(strArr);
                    listAsList.getClass();
                    pb pbVar = new pb(new zx(str, new up1(listAsList, b)), (byte) 2);
                    ArrayList arrayList = new ArrayList(wo.z(pbVar, 10));
                    Iterator it = pbVar.iterator();
                    while (true) {
                        yx yxVar = (yx) it;
                        if (!yxVar.hasNext()) {
                            break;
                        }
                        dm0 dm0Var = (dm0) yxVar.next();
                        dm0Var.getClass();
                        arrayList.add(str.subSequence(dm0Var.a, dm0Var.b + 1).toString());
                    }
                    listB = arrayList;
                }
                String strE = listB.size() == 1 ? (String) listB.get(0) : (String) uo.M(listB);
                if (strE.length() > 127) {
                    strE = ty1.E(strE);
                }
                workSpec2.setTraceTag(strE);
            } else if (traceTag.length() > 127) {
                this.c.setTraceTag(ty1.E(traceTag));
            }
            UUID uuidRandomUUID = UUID.randomUUID();
            uuidRandomUUID.getClass();
            this.b = uuidRandomUUID;
            String string = uuidRandomUUID.toString();
            string.getClass();
            this.c = new WorkSpec(string, this.c);
            return w;
        }

        public final B keepResultsForAtLeast(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            this.c.minimumRetentionDuration = timeUnit.toMillis(j);
            return (B) b();
        }

        public final B setBackoffCriteria(BackoffPolicy backoffPolicy, long j, TimeUnit timeUnit) {
            backoffPolicy.getClass();
            timeUnit.getClass();
            this.a = true;
            WorkSpec workSpec = this.c;
            workSpec.backoffPolicy = backoffPolicy;
            workSpec.setBackoffDelayDuration(timeUnit.toMillis(j));
            return (B) b();
        }

        public final B setConstraints(Constraints constraints) {
            constraints.getClass();
            this.c.constraints = constraints;
            return (B) b();
        }

        public B setExpedited(OutOfQuotaPolicy outOfQuotaPolicy) {
            outOfQuotaPolicy.getClass();
            WorkSpec workSpec = this.c;
            workSpec.expedited = true;
            workSpec.outOfQuotaPolicy = outOfQuotaPolicy;
            return (B) b();
        }

        public B setInitialDelay(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            this.c.initialDelay = timeUnit.toMillis(j);
            if (hu0.MAX_VALUE - System.currentTimeMillis() > this.c.initialDelay) {
                return (B) b();
            }
            jj1.h("The given initial delay is too large and will cause an overflow!");
            return null;
        }

        public final B setInitialRunAttemptCount(int i) {
            this.c.runAttemptCount = i;
            return (B) b();
        }

        public final B setInitialState(WorkInfo.State state) {
            state.getClass();
            this.c.state = state;
            return (B) b();
        }

        public final B setInputData(Data data) {
            data.getClass();
            this.c.input = data;
            return (B) b();
        }

        public final B setScheduleRequestedAt(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            this.c.scheduleRequestedAt = timeUnit.toMillis(j);
            return (B) b();
        }

        public final B keepResultsForAtLeast(Duration duration) {
            duration.getClass();
            this.c.minimumRetentionDuration = e1.g0(duration);
            return (B) b();
        }

        public final B setBackoffCriteria(BackoffPolicy backoffPolicy, Duration duration) {
            backoffPolicy.getClass();
            duration.getClass();
            this.a = true;
            WorkSpec workSpec = this.c;
            workSpec.backoffPolicy = backoffPolicy;
            workSpec.setBackoffDelayDuration(e1.g0(duration));
            return (B) b();
        }

        public B setInitialDelay(Duration duration) {
            duration.getClass();
            this.c.initialDelay = e1.g0(duration);
            if (hu0.MAX_VALUE - System.currentTimeMillis() > this.c.initialDelay) {
                return (B) b();
            }
            jj1.h("The given initial delay is too large and will cause an overflow!");
            return null;
        }
    }
}
