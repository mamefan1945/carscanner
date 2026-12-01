package androidx.work;

import defpackage.g60;
import kotlin.enums.EnumEntries;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ExistingPeriodicWorkPolicy {
    public static final ExistingPeriodicWorkPolicy CANCEL_AND_REENQUEUE;
    public static final ExistingPeriodicWorkPolicy KEEP;
    public static final ExistingPeriodicWorkPolicy REPLACE;
    public static final ExistingPeriodicWorkPolicy UPDATE;
    public static final /* synthetic */ ExistingPeriodicWorkPolicy[] a;
    public static final /* synthetic */ g60 b;

    static {
        ExistingPeriodicWorkPolicy existingPeriodicWorkPolicy = new ExistingPeriodicWorkPolicy("REPLACE", 0);
        REPLACE = existingPeriodicWorkPolicy;
        ExistingPeriodicWorkPolicy existingPeriodicWorkPolicy2 = new ExistingPeriodicWorkPolicy("KEEP", 1);
        KEEP = existingPeriodicWorkPolicy2;
        ExistingPeriodicWorkPolicy existingPeriodicWorkPolicy3 = new ExistingPeriodicWorkPolicy("UPDATE", 2);
        UPDATE = existingPeriodicWorkPolicy3;
        ExistingPeriodicWorkPolicy existingPeriodicWorkPolicy4 = new ExistingPeriodicWorkPolicy("CANCEL_AND_REENQUEUE", 3);
        CANCEL_AND_REENQUEUE = existingPeriodicWorkPolicy4;
        ExistingPeriodicWorkPolicy[] existingPeriodicWorkPolicyArr = {existingPeriodicWorkPolicy, existingPeriodicWorkPolicy2, existingPeriodicWorkPolicy3, existingPeriodicWorkPolicy4};
        a = existingPeriodicWorkPolicyArr;
        b = new g60(existingPeriodicWorkPolicyArr);
    }

    public static EnumEntries<ExistingPeriodicWorkPolicy> getEntries() {
        return b;
    }

    public static ExistingPeriodicWorkPolicy valueOf(String str) {
        return (ExistingPeriodicWorkPolicy) Enum.valueOf(ExistingPeriodicWorkPolicy.class, str);
    }

    public static ExistingPeriodicWorkPolicy[] values() {
        return (ExistingPeriodicWorkPolicy[]) a.clone();
    }
}
