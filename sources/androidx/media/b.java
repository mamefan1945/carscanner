package androidx.media;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends a {
    @Override // androidx.media.a, androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl build() {
        return new AudioAttributesImplApi26(this.a.build(), 0);
    }

    @Override // androidx.media.a, androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder d(int i) {
        this.a.setUsage(i);
        return this;
    }

    @Override // androidx.media.a
    /* JADX INFO: renamed from: e */
    public final a d(int i) {
        this.a.setUsage(i);
        return this;
    }
}
