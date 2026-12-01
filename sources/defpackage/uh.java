package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class uh extends Exception {
    /* JADX WARN: Illegal instructions before constructor call */
    public uh(String str, th thVar) {
        StringBuilder sbU = b2.u(str, ", frames: ");
        sbU.append(thVar.a());
        super(sbU.toString());
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public uh(String str, th thVar, Exception exc) {
        StringBuilder sbU = b2.u(str, ", frames: ");
        sbU.append(thVar.a());
        super(sbU.toString(), exc);
    }
}
