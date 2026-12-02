import { useState } from "react";
import { Button, Modal, Tooltip } from "@heroui/react";
import { GoogleLogin, GoogleOAuthProvider } from "@react-oauth/google";
import { getAuthErrorMessage } from "../api/auth.client";
import { useAuth } from "../hooks/useAuth";

export default function ExternalLogin() {
    const [googleScriptError, setGoogleScriptError] = useState(false);
    const [googleError, setGoogleError] = useState("");
    const [isLinking, setIsLinking] = useState(false);
    const [linkingUnavailable, setLinkingUnavailable] = useState(false);
    const { externalLoginMutation, linkingConflict, clearLinkingConflict } = useAuth();
    const googleClientId = import.meta.env.VITE_GOOGLE_CLIENT_ID?.trim();

    const closeLinkingModal = () => {
        clearLinkingConflict();
        externalLoginMutation.reset();
        setIsLinking(false);
        setLinkingUnavailable(false);
    };

    return (
        <div className="space-y-3">
            {!googleClientId && (
                <p role="alert" className="text-sm text-red-700">
                    Google login is not configured. Set VITE_GOOGLE_CLIENT_ID.
                </p>
            )}
            {googleClientId && (
                <GoogleOAuthProvider clientId={googleClientId} onScriptLoadError={() => setGoogleScriptError(true)}>
                    <div className="flex justify-center" inert={externalLoginMutation.isPending}>
                        <GoogleLogin
                            ux_mode="popup"
                            theme="outline"
                            shape="pill"
                            size="large"
                            width={Math.min(384, window.innerWidth - 48)}
                            onSuccess={({ credential }) => {
                                setGoogleError("");
                                if (!credential) {
                                    setGoogleError("Google did not return an ID token. Please try again.");
                                    return;
                                }
                                console.log("Google credential:", credential);
                                externalLoginMutation.mutate({ provider: "Google", token: credential });
                            }}
                            onError={() => setGoogleError("Google login failed. Please try again.")}
                        />
                    </div>
                </GoogleOAuthProvider>
            )}
            {googleScriptError && (
                <p role="alert" className="text-sm text-red-700">
                    Unable to load Google login. Check your connection and reload the page.
                </p>
            )}
            {googleError && (
                <p role="alert" className="text-sm text-red-700">
                    {googleError}
                </p>
            )}
            {externalLoginMutation.isPending && (
                <p role="status" className="text-sm text-stone-600">
                    Completing Google login...
                </p>
            )}
            {externalLoginMutation.error && !linkingConflict && (
                <p role="alert" className="text-sm text-red-700">
                    {getAuthErrorMessage(externalLoginMutation.error)}
                </p>
            )}
            {externalLoginMutation.isSuccess && (
                <p role="status" className="text-sm text-green-800">
                    Logged in successfully.
                </p>
            )}
            <Modal isOpen={linkingConflict !== null} onOpenChange={(isOpen) => {
                if (!isOpen) closeLinkingModal();
            }}>
                <Modal.Backdrop variant="blur">
                    <Modal.Container size="md">
                        <Modal.Dialog>
                            <Modal.Header>
                                <Modal.Heading>{isLinking ? "Link account" : "Account already exists"}</Modal.Heading>
                            </Modal.Header>
                            <form onSubmit={(event) => {
                                event.preventDefault();
                                setLinkingUnavailable(true);
                            }}>
                                <Modal.Body>
                                    {!isLinking ? (
                                        <p>{linkingConflict?.message || "This email already has an account. Account linking is required."}</p>
                                    ) : (
                                        <div className="space-y-4">
                                            {linkingConflict?.email && (
                                                <div className="space-y-2">
                                                    <label htmlFor="link-email" className="text-sm font-medium text-stone-800">Email</label>
                                                    <input id="link-email" type="email" autoComplete="username" value={linkingConflict.email} readOnly className="h-12 w-full rounded-xl border border-stone-300 bg-stone-100 px-4 text-stone-900" />
                                                </div>
                                            )}
                                            <div className="space-y-2">
                                                <label htmlFor="link-password" className="text-sm font-medium text-stone-800">Password</label>
                                                <input id="link-password" name="password" type="password" autoComplete="current-password" placeholder="Enter your password" maxLength={128} required className="h-12 w-full rounded-xl border border-stone-300 bg-white px-4 text-stone-900 outline-none focus:border-rose-500 focus:ring-2 focus:ring-rose-200" />
                                            </div>
                                            {linkingUnavailable && <p role="status" className="text-sm text-stone-600">Account linking is not available yet.</p>}
                                        </div>
                                    )}
                                </Modal.Body>
                                <Modal.Footer>
                                    <Button type="button" variant="secondary" onPress={closeLinkingModal}>Cancel</Button>
                                    {isLinking ? (
                                        <Button type="submit" className="bg-rose-700 text-white">Proceed</Button>
                                    ) : (
                                        <Button type="button" className="bg-rose-700 text-white" onPress={() => setIsLinking(true)}>Link account</Button>
                                    )}
                                </Modal.Footer>
                            </form>
                        </Modal.Dialog>
                    </Modal.Container>
                </Modal.Backdrop>
            </Modal>
            <Tooltip delay={0}>
                <Tooltip.Trigger className="w-full rounded-xl" tabIndex={0} aria-label="Microsoft login unavailable">
                    <Button type="button" className="h-12 w-full bg-rose-700 text-white disabled:opacity-100" isDisabled>
                        Login with Microsoft
                    </Button>
                </Tooltip.Trigger>
                <Tooltip.Content arrowBoundaryOffset={0}>this provider is not available at this time</Tooltip.Content>
            </Tooltip>
        </div>
    );
}
