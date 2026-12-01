package defpackage;

import com.bumptech.glide.load.Key;
import com.bumptech.glide.load.Options;
import com.bumptech.glide.util.Preconditions;
import java.security.MessageDigest;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a60 implements Key {
    public final Object a;
    public final int b;
    public final int c;
    public final Class d;
    public final Class e;
    public final Key f;
    public final Map g;
    public final Options h;
    public int i;

    public a60(Object obj, Key key, int i, int i2, Map map, Class cls, Class cls2, Options options) {
        this.a = Preconditions.checkNotNull(obj);
        this.f = (Key) Preconditions.checkNotNull(key, "Signature must not be null");
        this.b = i;
        this.c = i2;
        this.g = (Map) Preconditions.checkNotNull(map);
        this.d = (Class) Preconditions.checkNotNull(cls, "Resource class must not be null");
        this.e = (Class) Preconditions.checkNotNull(cls2, "Transcode class must not be null");
        this.h = (Options) Preconditions.checkNotNull(options);
    }

    @Override // com.bumptech.glide.load.Key
    public final boolean equals(Object obj) {
        if (obj instanceof a60) {
            a60 a60Var = (a60) obj;
            if (this.a.equals(a60Var.a) && this.f.equals(a60Var.f) && this.c == a60Var.c && this.b == a60Var.b && this.g.equals(a60Var.g) && this.d.equals(a60Var.d) && this.e.equals(a60Var.e) && this.h.equals(a60Var.h)) {
                return true;
            }
        }
        return false;
    }

    @Override // com.bumptech.glide.load.Key
    public final int hashCode() {
        int i = this.i;
        if (i != 0) {
            return i;
        }
        int iHashCode = this.a.hashCode();
        this.i = iHashCode;
        int iHashCode2 = ((((this.f.hashCode() + (iHashCode * 31)) * 31) + this.b) * 31) + this.c;
        this.i = iHashCode2;
        int iHashCode3 = this.g.hashCode() + (iHashCode2 * 31);
        this.i = iHashCode3;
        int iHashCode4 = this.d.hashCode() + (iHashCode3 * 31);
        this.i = iHashCode4;
        int iHashCode5 = this.e.hashCode() + (iHashCode4 * 31);
        this.i = iHashCode5;
        int iHashCode6 = this.h.a.hashCode() + (iHashCode5 * 31);
        this.i = iHashCode6;
        return iHashCode6;
    }

    public final String toString() {
        return "EngineKey{model=" + this.a + ", width=" + this.b + ", height=" + this.c + ", resourceClass=" + this.d + ", transcodeClass=" + this.e + ", signature=" + this.f + ", hashCode=" + this.i + ", transformations=" + this.g + ", options=" + this.h + '}';
    }

    @Override // com.bumptech.glide.load.Key
    public final void updateDiskCacheKey(MessageDigest messageDigest) {
        throw new UnsupportedOperationException();
    }
}
