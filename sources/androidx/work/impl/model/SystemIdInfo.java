package androidx.work.impl.model;

import defpackage.im0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SystemIdInfo {
    public final int a;
    public final int systemId;
    public final String workSpecId;

    public SystemIdInfo(String str, int i, int i2) {
        str.getClass();
        this.workSpecId = str;
        this.a = i;
        this.systemId = i2;
    }

    public final String component1() {
        return this.workSpecId;
    }

    public final int component2() {
        return this.a;
    }

    public final int component3() {
        return this.systemId;
    }

    public final SystemIdInfo copy(String str, int i, int i2) {
        str.getClass();
        return new SystemIdInfo(str, i, i2);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SystemIdInfo)) {
            return false;
        }
        SystemIdInfo systemIdInfo = (SystemIdInfo) obj;
        return im0.c(this.workSpecId, systemIdInfo.workSpecId) && this.a == systemIdInfo.a && this.systemId == systemIdInfo.systemId;
    }

    public final int getGeneration() {
        return this.a;
    }

    public final int hashCode() {
        return (((this.workSpecId.hashCode() * 31) + this.a) * 31) + this.systemId;
    }

    public final String toString() {
        return "SystemIdInfo(workSpecId=" + this.workSpecId + ", generation=" + this.a + ", systemId=" + this.systemId + ')';
    }
}
