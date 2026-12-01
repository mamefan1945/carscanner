package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.FullScreenContentCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class er2 extends rq2 {
    public final /* synthetic */ byte a = 1;
    public FullScreenContentCallback b;

    public er2(FullScreenContentCallback fullScreenContentCallback) {
        super("com.google.android.gms.ads.internal.client.IFullScreenContentCallback");
        this.b = fullScreenContentCallback;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        switch (this.a) {
            case 0:
                if (i == 1) {
                    FullScreenContentCallback fullScreenContentCallback = this.b;
                    if (fullScreenContentCallback != null) {
                        fullScreenContentCallback.onAdShowedFullScreenContent();
                    }
                } else if (i == 2) {
                    FullScreenContentCallback fullScreenContentCallback2 = this.b;
                    if (fullScreenContentCallback2 != null) {
                        fullScreenContentCallback2.onAdDismissedFullScreenContent();
                    }
                } else if (i == 3) {
                    j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
                    sq2.b(parcel);
                    FullScreenContentCallback fullScreenContentCallback3 = this.b;
                    if (fullScreenContentCallback3 != null) {
                        fullScreenContentCallback3.onAdFailedToShowFullScreenContent(j73Var.a());
                    }
                } else if (i == 4) {
                    FullScreenContentCallback fullScreenContentCallback4 = this.b;
                    if (fullScreenContentCallback4 != null) {
                        fullScreenContentCallback4.onAdImpression();
                    }
                } else {
                    if (i != 5) {
                        return false;
                    }
                    FullScreenContentCallback fullScreenContentCallback5 = this.b;
                    if (fullScreenContentCallback5 != null) {
                        fullScreenContentCallback5.onAdClicked();
                    }
                }
                parcel2.writeNoException();
                return true;
            default:
                FullScreenContentCallback fullScreenContentCallback6 = this.b;
                if (i == 1) {
                    j73 j73Var2 = (j73) sq2.a(parcel, j73.CREATOR);
                    sq2.b(parcel);
                    if (fullScreenContentCallback6 != null) {
                        fullScreenContentCallback6.onAdFailedToShowFullScreenContent(j73Var2.a());
                    }
                } else if (i != 2) {
                    if (i != 3) {
                        if (i != 4) {
                            if (i != 5) {
                                return false;
                            }
                            if (fullScreenContentCallback6 != null) {
                                fullScreenContentCallback6.onAdClicked();
                            }
                        } else if (fullScreenContentCallback6 != null) {
                            fullScreenContentCallback6.onAdImpression();
                        }
                    } else if (fullScreenContentCallback6 != null) {
                        fullScreenContentCallback6.onAdDismissedFullScreenContent();
                    }
                } else if (fullScreenContentCallback6 != null) {
                    fullScreenContentCallback6.onAdShowedFullScreenContent();
                }
                parcel2.writeNoException();
                return true;
        }
    }

    public /* synthetic */ er2(String str) {
        super(str);
    }
}
