package defpackage;

import android.net.Uri;
import android.os.Bundle;
import android.os.IInterface;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface oj0 extends IInterface {
    public static final String DESCRIPTOR = "android$support$customtabs$ICustomTabsService".replace('$', '.');

    boolean H(su suVar, Bundle bundle);

    Bundle L(String str, Bundle bundle);

    boolean M(lj0 lj0Var, Bundle bundle);

    boolean M0(int i, lj0 lj0Var, Uri uri, Bundle bundle);

    boolean N0(su suVar);

    boolean O(mu muVar, Bundle bundle);

    boolean Q0(lj0 lj0Var, pj0 pj0Var, Bundle bundle);

    boolean T(long j);

    void U(lj0 lj0Var, List list, Bundle bundle);

    boolean d0(lj0 lj0Var, Uri uri);

    boolean o(lj0 lj0Var, Uri uri, Bundle bundle, List list);

    boolean p(int i, lj0 lj0Var, Uri uri, Bundle bundle);

    void q(lj0 lj0Var, Uri uri, Bundle bundle);

    boolean r0(lj0 lj0Var, Bundle bundle);

    boolean y0(lj0 lj0Var, Uri uri, Bundle bundle);

    int z0(lj0 lj0Var, String str, Bundle bundle);
}
