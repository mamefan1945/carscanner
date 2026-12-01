package androidx.work;

import defpackage.g60;
import kotlin.enums.EnumEntries;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class BackoffPolicy {
    public static final BackoffPolicy EXPONENTIAL;
    public static final BackoffPolicy LINEAR;
    public static final /* synthetic */ BackoffPolicy[] a;
    public static final /* synthetic */ g60 b;

    static {
        BackoffPolicy backoffPolicy = new BackoffPolicy("EXPONENTIAL", 0);
        EXPONENTIAL = backoffPolicy;
        BackoffPolicy backoffPolicy2 = new BackoffPolicy("LINEAR", 1);
        LINEAR = backoffPolicy2;
        BackoffPolicy[] backoffPolicyArr = {backoffPolicy, backoffPolicy2};
        a = backoffPolicyArr;
        b = new g60(backoffPolicyArr);
    }

    public static EnumEntries<BackoffPolicy> getEntries() {
        return b;
    }

    public static BackoffPolicy valueOf(String str) {
        return (BackoffPolicy) Enum.valueOf(BackoffPolicy.class, str);
    }

    public static BackoffPolicy[] values() {
        return (BackoffPolicy[]) a.clone();
    }
}
