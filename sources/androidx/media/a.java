package androidx.media;

import android.media.AudioAttributes;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class a implements AudioAttributesImpl.Builder {
    public final AudioAttributes.Builder a;

    public a(Object obj) {
        this.a = new AudioAttributes.Builder((AudioAttributes) obj);
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder a(int i) {
        this.a.setFlags(i);
        return this;
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder b(int i) {
        this.a.setLegacyStreamType(i);
        return this;
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public AudioAttributesImpl build() {
        return new AudioAttributesImplApi21(this.a.build(), 0);
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    public final AudioAttributesImpl.Builder c(int i) {
        this.a.setContentType(i);
        return this;
    }

    @Override // androidx.media.AudioAttributesImpl.Builder
    /* JADX INFO: renamed from: e, reason: merged with bridge method [inline-methods] */
    public a d(int i) {
        if (i == 16) {
            i = 12;
        }
        this.a.setUsage(i);
        return this;
    }

    public a() {
        this.a = new AudioAttributes.Builder();
    }
}
