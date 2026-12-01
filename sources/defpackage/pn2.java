package defpackage;

import android.R;
import android.content.Context;
import android.content.Intent;
import android.os.Bundle;
import android.os.RemoteException;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.maps.GoogleMapOptions;
import com.google.android.gms.maps.MapView;
import com.google.android.gms.maps.MapsInitializer;
import com.google.android.gms.maps.OnMapReadyCallback;
import java.util.ArrayList;
import java.util.LinkedList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pn2 {
    public ao a;
    public Bundle b;
    public LinkedList c;
    public final MapView e;
    public final Context f;
    public final GoogleMapOptions g;
    protected d91 zza;
    public final k11 d = new k11(this, (byte) 16);
    public final ArrayList h = new ArrayList();

    public pn2(MapView mapView, Context context, GoogleMapOptions googleMapOptions) {
        this.e = mapView;
        this.f = context;
        this.g = googleMapOptions;
    }

    public static void a(MapView mapView) {
        GoogleApiAvailability googleApiAvailability = GoogleApiAvailability.getInstance();
        Context context = mapView.getContext();
        int iIsGooglePlayServicesAvailable = googleApiAvailability.isGooglePlayServicesAvailable(context);
        String strB = kk2.b(context, iIsGooglePlayServicesAvailable);
        String strC = kk2.c(context, iIsGooglePlayServicesAvailable);
        LinearLayout linearLayout = new LinearLayout(mapView.getContext());
        linearLayout.setOrientation(1);
        linearLayout.setLayoutParams(new FrameLayout.LayoutParams(-2, -2));
        mapView.addView(linearLayout);
        TextView textView = new TextView(mapView.getContext());
        textView.setLayoutParams(new FrameLayout.LayoutParams(-2, -2));
        textView.setText(strB);
        linearLayout.addView(textView);
        Intent errorResolutionIntent = googleApiAvailability.getErrorResolutionIntent(context, iIsGooglePlayServicesAvailable, null);
        if (errorResolutionIntent != null) {
            Button button = new Button(context);
            button.setId(R.id.button1);
            button.setLayoutParams(new FrameLayout.LayoutParams(-2, -2));
            button.setText(strC);
            linearLayout.addView(button);
            button.setOnClickListener(new sw0(context, errorResolutionIntent));
        }
    }

    public final void b(int i) {
        while (!this.c.isEmpty() && ((ok2) this.c.getLast()).a() >= i) {
            this.c.removeLast();
        }
    }

    public final void c(Bundle bundle, ok2 ok2Var) {
        if (this.a != null) {
            ok2Var.b();
            return;
        }
        LinkedList linkedList = this.c;
        if (linkedList == null) {
            linkedList = new LinkedList();
            this.c = linkedList;
        }
        linkedList.add(ok2Var);
        if (bundle != null) {
            Bundle bundle2 = this.b;
            if (bundle2 == null) {
                this.b = (Bundle) bundle.clone();
            } else {
                bundle2.putAll(bundle);
            }
        }
        k11 k11Var = this.d;
        this.zza = k11Var;
        if (k11Var == null || this.a != null) {
            return;
        }
        try {
            Context context = this.f;
            MapsInitializer.initialize(context);
            ug3 ug3VarT1 = h03.a(context, null).t1(new m81(context), this.g);
            if (ug3VarT1 == null) {
                return;
            }
            ((k11) this.zza).d(new ao(this.e, ug3VarT1));
            ArrayList arrayList = this.h;
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                this.a.m((OnMapReadyCallback) obj);
            }
            arrayList.clear();
        } catch (RemoteException e) {
            ui2.g(e);
        } catch (xg0 unused) {
        }
    }
}
